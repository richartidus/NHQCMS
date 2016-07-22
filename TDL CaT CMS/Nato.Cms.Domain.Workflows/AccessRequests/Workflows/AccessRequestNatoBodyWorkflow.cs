using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for users that have selected a <see cref="NatoBody"/> as their
    /// Organisation.
    /// </summary>
    public class AccessRequestNatoBodyWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestNatoBodyWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNatoBodyWorkflow(
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
                : base(unitOfWork, urlService, mailHandler, account)
        {
        }

        /// <summary>
        /// Gets the available roles for the work flow.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="accessRequest">The current access request that is being used to request roles.</param>
        /// <returns>Available roles for the work flow.</returns>
        public static IEnumerable<AccountRole> GetAvailableRoles(UnitOfWork unitOfWork, IAccessRequestViewModel accessRequest)
        {
            var allowedRoles = new List<AccountRole>();

            if (accessRequest.GroupId.HasValue && accessRequest.OrganisationId.HasValue)
            {
                allowedRoles.Add(AccountRole.HeadOfDelegation);

                var group = unitOfWork.GetRepository<Group>().Get(accessRequest.GroupId.Value);
                var natoBody = unitOfWork.GetRepository<NatoBody>().Get(accessRequest.OrganisationId.Value);

                if (group.HasActiveHod(natoBody))
                {
                    allowedRoles.Add(AccountRole.User);
                }
            }

            return allowedRoles;
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public override void NotifySubmission()
        {
            NotifySubmission(Account);
        }

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        public override void Approve(User invoker, AccountRole actualRole)
        {
            CheckInvokerCanPerformAction(invoker, GetHodForRequestedRole(Account.Role));
            CheckAccountHasStatus(AccountStatus.AwaitingApproval);

            ApproveAccount(actualRole);

            var usersToNotify = GetApprovalAccounts(Account.Group, AccountRole.GroupManager).Select(account => account.User);
            foreach (var userToNotify in usersToNotify)
            {
                var notificationService = new NotificationService(UnitOfWork, MailHandler, UrlService);
                notificationService.SendNotification(
                    userToNotify,
                    Account.Group,
                    Notification.Categories.Action,
                    $"A Head of Delegation has approved {User.FullName}'s access request for the group {Account.Group.Name}. A manager must now activate or reject the access request.",
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Activates a user's account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public override void Activate(User invoker, AccountRole? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker, AccountRole.GroupManager);
            CheckAccountHasStatus(AccountStatus.AwaitingActivation);

            // Ensure group manager has set the actual role required if not already set by the HoD.
            GroupManagerUpdateAccountRole(actualRole);

            // Capture whether this is the first HoD account.
            var accountIsFirstHod = AccountIsFirstHeadOfDelegation();

            ActivateAccount();

            // If this is the first HoD account, ensure any other requests are updated.
            if (accountIsFirstHod)
            {
                UpdateExistingHeadOfDelegationRequests();
            }
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and access request.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>
        /// <see cref="Account.AccountStatus.AwaitingApproval"/> if a HoD can approve the pending account,
        /// <see cref="Account.AccountStatus.AwaitingActivation"/> otherwise.
        /// </returns>
        protected override AccountStatus GetPendingStatus(IAccessRequestViewModel request, Group group)
        {
            var status = AccountStatus.AwaitingApproval;

            var body = User.GetParticipatingEntity();
            if (group.HasActiveHod(body) == false)
            {
                // If no Head of Delegations exist, the account request will go to Group Manager.
                status = AccountStatus.AwaitingActivation;
            }

            return status;
        }

        /// <summary>
        /// Returns a boolean value indicating whether the account to be activated is the first <see cref="AccountRole.HeadOfDelegation"/> or
        /// <see cref="AccountRole.LimitedHeadOfDelegation"/> for that <see cref="NatoBody"/>.
        /// </summary>
        /// <returns>
        /// Boolean value indicating whether the account to be activated is the first <see cref="AccountRole.HeadOfDelegation"/> or
        /// <see cref="AccountRole.LimitedHeadOfDelegation"/> for that <see cref="NatoBody"/>.
        /// </returns>
        private bool AccountIsFirstHeadOfDelegation()
        {
            return Account.Group.HasActiveHod(Account.User.GetParticipatingEntity()) == false && Account.Role.IsHeadOfDelegation();
        }

        /// <summary>
        /// Update the existing requests for the <see cref="AccountRole.LimitedHeadOfDelegation"/> and <see cref="AccountRole.HeadOfDelegation"/>
        /// users.
        /// </summary>
        private void UpdateExistingHeadOfDelegationRequests()
        {
            var accountsToUpdate = UnitOfWork.GetRepository<Account>()
                .Get()
                .Where(account => account.Status == AccountStatus.AwaitingActivation
                    && account.Group.Id == Account.Group.Id
                    && account.User.GetParticipatingEntity().Id == User.GetParticipatingEntity().Id
                    && account.Role.IsHeadOfDelegation());

            foreach (var account in accountsToUpdate)
            {
                account.Status = AccountStatus.AwaitingApproval;
                UnitOfWork.GetRepository<Account>().Save(account);
                NotifySubmission(account);
            }
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        /// <param name="account">Account to notify submission for.</param>
        private void NotifySubmission(Account account)
        {
            var usersToNotify = default(IEnumerable<User>);

            switch (account.Status)
            {
                case AccountStatus.AwaitingApproval:
                    usersToNotify =
                        GetApprovalAccounts(account.Group, GetHodForRequestedRole(account.Role), User.GetParticipatingEntity().Id)
                            .Select(approvalAccount => approvalAccount.User);
                    break;
                case AccountStatus.AwaitingActivation:
                    usersToNotify = GetApprovalAccounts(account.Group, AccountRole.GroupManager)
                        .Select(approvalAccount => approvalAccount.User);
                    break;
                default:
                    throw new InvalidAccountStatusException("Account is not in the required state.");
            }

            if (usersToNotify.Any() == false)
            {
                throw new NoNotificationUsersException("No users to notify.");
            }

            foreach (var user in usersToNotify)
            {
                var notificationService = new NotificationService(UnitOfWork, MailHandler, UrlService);
                notificationService.SendNotification(
                    user,
                    account.Group,
                    Notification.Categories.Action,
                    $"A new access request for the group {account.Group.Name} has been submitted by {account.User.FullName}.",
                    "User",
                    "Pending");
            }
        }
    }
}
