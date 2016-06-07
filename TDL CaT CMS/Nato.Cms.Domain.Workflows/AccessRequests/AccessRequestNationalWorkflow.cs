using System;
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

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestNationalWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestNationalWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNationalWorkflow(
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
        public static IEnumerable<Role> GetAvailableRoles(UnitOfWork unitOfWork, IAccessRequest accessRequest)
        {
            var allowedRoles = new List<Role>();

            if (accessRequest.GroupId.HasValue)
            {
                allowedRoles.Add(Role.NatoHeadOfDelegation);

                var group = unitOfWork.GetRepository<Group>().Get(accessRequest.GroupId.Value);
                var nation = unitOfWork.GetRepository<Nation>().Get(accessRequest.NationId);

                if (group.HasActiveHod(nation))
                {
                    allowedRoles.Add(Role.NatoUser);
                }
            }

            return allowedRoles;
        }

        /// <summary>
        /// Stores an access request in the database ready for approval.
        /// </summary>
        /// <param name="request">Access request to store within the database.</param>
        public override void CreateRequest(IAccessRequest request)
        {
            User = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(User);

            Account = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="Account"/> for.</param>
        /// <param name="user">User to create account for.</param>
        public override void CreateRequestForExistingUser(IAccessRequest request, User user)
        {
            User = user;

            Account = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(Account);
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
        public override void Approve(User invoker, Role actualRole)
        {
            CheckInvokerCanPerformAction(invoker, GetNatoOrLimitedHod(Account.Role));
            CheckAccountHasStatus(Account.AccountStatus.AwaitingApproval);

            Account.Role = GetNatoOrLimitedRole(User.Nationality, actualRole);
            Account.Approved = true;
            Account.Status = Account.AccountStatus.AwaitingActivation;
            UnitOfWork.GetRepository<Account>().Save(Account);

            var usersToNotify = GetApprovalAccounts(Role.GroupManager, Account.Group)
                .Select(account => account.User);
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
        /// Activates a users account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public override void Activate(User invoker, Role? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker, Role.GroupManager);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingActivation);

            ManagerUpdateAccountUserType(actualRole);
            var accountIsFirstHod = AccountIsFirstHeadOfDelegation();

            Account.Activated = true;

            if (UserHasMembershipAccount() == false)
            {
                CreateCreationToken();
            }
            else
            {
                ActivateAccount();
            }

            UnitOfWork.GetRepository<User>().Save(User);
            UnitOfWork.GetRepository<Account>().Save(Account);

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
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        protected override Account.AccountStatus GetPendingStatus(
         IAccessRequest request,
         Group group)
        {
            var nation = UnitOfWork.GetRepository<Nation>().Get(request.NationId);
            var status = Account.AccountStatus.AwaitingApproval;
            if (group.HasActiveHod(nation) == false)
            {
                // If no Head of Delegations exist, the account request will go to Group Manager.
                status = Account.AccountStatus.AwaitingActivation;
            }

            return status;
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        protected override Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            var requestedGroup = default(Group);

            if (request.GroupId.HasValue)
            {
                requestedGroup = UnitOfWork.GetRepository<Group>().Get(request.GroupId.Value);
            }
            else
            {
                throw new ArgumentException("Could not obtain the requested group.");
            }

            var account = new Account
            {
                User = User,
                Group = requestedGroup,
                Role = GetRole(request),
                Status = GetPendingStatus(request, requestedGroup),
                RequestReason = request.Reason,
                RecieveEmailNotifications = true
            };

            return account;
        }

        /// <summary>
        /// Returns a boolean value indicating whether the account to be activated is the first <see cref="Role.NatoHeadOfDelegation"/> or
        /// <see cref="Role.LimitedHeadOfDelegation"/> for that <see cref="Nation"/>.
        /// </summary>
        /// <returns>
        /// Boolean value indicating whether the account to be activated is the first <see cref="Role.NatoHeadOfDelegation"/> or
        /// <see cref="Role.LimitedHeadOfDelegation"/> for that <see cref="Nation"/>.
        /// </returns>
        private bool AccountIsFirstHeadOfDelegation()
        {
            var group = Account.Group;
            var nationality = Account.User.Nationality;

            return group.HasActiveHod(nationality) == false
                && (Account.Role == Role.LimitedHeadOfDelegation
                || Account.Role == Role.NatoHeadOfDelegation);
        }

        /// <summary>
        /// Update the existing requests for the <see cref="Role.LimitedHeadOfDelegation"/> and <see cref="Role.NatoHeadOfDelegation"/>
        /// users.
        /// </summary>
        private void UpdateExistingHeadOfDelegationRequests()
        {
            var accountsToUpdate = UnitOfWork.GetRepository<Account>()
                .Get(account => account.Status == Account.AccountStatus.AwaitingActivation
                    && account.Group.Equals(Account.Group)
                    && account.User.Nationality.Equals(Account.User.Nationality)
                    && (account.Role == Role.LimitedHeadOfDelegation || account.Role == Role.NatoHeadOfDelegation));

            foreach (var account in accountsToUpdate)
            {
                account.Status = Account.AccountStatus.AwaitingApproval;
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
                case Account.AccountStatus.AwaitingApproval:
                    usersToNotify =
                        GetApprovalAccounts(
                            GetNatoOrLimitedHod(account.Role),
                            account.Group,
                            User.GetParticipatingEntity().Id)
                            .Select(approvalAccount => approvalAccount.User);
                    break;
                case Account.AccountStatus.AwaitingActivation:
                    usersToNotify = GetApprovalAccounts(Role.GroupManager, account.Group)
                        .Select(approvalAccount => approvalAccount.User);
                    break;
                default:
                    throw new InvalidAccountStatusException("Account is not in the required state.");
            }

            if (!usersToNotify.Any())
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

        /// <summary>
        /// Checks if a manager needs to set an actual user type and updates it if necessary.
        /// </summary>
        /// <param name="actualUserType">The actual role for the request if the manager needs to define it.</param>
        private void ManagerUpdateAccountUserType(Role? actualUserType)
        {
            if (Account.Approved == false)
            {
                if (actualUserType == null)
                {
                    throw new ArgumentException("Actual role needs to be defined.");
                }

                Account.Role = GetNatoOrLimitedRole(User.Nationality, actualUserType.Value);
            }
        }
    }
}
