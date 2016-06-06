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
        /// <param name="group">The group that the user is requesting access to.</param>
        /// <param name="nation">The nation that the user is requesting access for.</param>
        /// <returns>Available roles for the work flow.</returns>
        public static IEnumerable<Role> GetAvailableRoles(Group group, Nation nation)
        {
            var roles = new List<Role>()
            {
                Role.NatoHeadOfDelegation
            };

            if (group.HasActiveHod(nation))
            {
                roles.Add(Role.NatoUser);
            }

            return roles;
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

            var usersToNotify = GetApprovalAccounts(Role.GroupManager, Account.Group.Id)
                .Select(account => account.User);
            foreach (var userToNotify in usersToNotify)
            {
                var notificationService = new NotificationService(UnitOfWork, MailHandler, UrlService);
                notificationService.SendNotification(
                    userToNotify,
                    Account.Group,
                    Notification.Categories.Action,
                    string.Format(
                        "A Head of Delegation has approved {0} {1}'s access request for the group {2}. " +
                        "A manager must now activate or reject the access request.",
                        User.FirstName,
                        User.LastName,
                        Account.Group.Name),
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
            var accountIsFirstHod = AccountIsFirstHeadOfDelegation(Account);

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
        /// <param name="accountToBeActivated">Account that is to be activated.</param>
        /// <returns>
        /// Boolean value indicating whether the account to be activated is the first <see cref="Role.NatoHeadOfDelegation"/> or
        /// <see cref="Role.LimitedHeadOfDelegation"/> for that <see cref="Nation"/>.
        /// </returns>
        private bool AccountIsFirstHeadOfDelegation(Account accountToBeActivated)
        {
            var group = accountToBeActivated.Group;
            var nationality = accountToBeActivated.User.Nationality;

            return (group.HasActiveHod(nationality) == false
                && Account.Role == Role.LimitedHeadOfDelegation)
                || Account.Role == Role.NatoHeadOfDelegation;
        }

        /// <summary>
        /// Update the existing requests for the <see cref="Role.LimitedHeadOfDelegation"/> and <see cref="Role.NatoHeadOfDelegation"/>
        /// users.
        /// </summary>
        private void UpdateExistingHeadOfDelegationRequests()
        {
            var accountsToUpdate = UnitOfWork.GetRepository<Account>()
                .Get(account => account.Status == Account.AccountStatus.AwaitingActivation)
                .Where(account => account.Group.Equals(Account.Group)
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
                            account.Group.Id,
                            User.GetParticipatingEntity().Id)
                            .Select(approvalAccount => approvalAccount.User);
                    break;
                case Account.AccountStatus.AwaitingActivation:
                    usersToNotify = GetApprovalAccounts(Role.GroupManager, account.Group.Id)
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
                    string.Format(
                        "A new access request for the group {0} has been submitted by {1} {2}.",
                        account.Group.Name,
                        account.User.FirstName,
                        account.User.LastName),
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="userType">The role the user needs to be able to approve this request.</param>
        /// <param name="groupId">ID of the group the user needs to be in.</param>
        /// <param name="participatingEntityId">ID of participating entity the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        private IEnumerable<Account> GetApprovalAccounts(Role userType, int groupId, int? participatingEntityId = null)
        {
            var accounts = UnitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == groupId
                    && account.Role == userType
                    && account.Status == Account.AccountStatus.Activated);

            if (userType == Role.NatoHeadOfDelegation || userType == Role.LimitedHeadOfDelegation)
            {
                accounts = accounts.Where(account => account.User.GetParticipatingEntity().Id == participatingEntityId);
            }

            return accounts;
        }

        /// <summary>
        /// Checks if the passed user can approve or activate the request.
        /// </summary>
        /// <param name="invoker">
        /// The user performing the action.
        /// </param>
        /// <param name="requiredRole">
        /// The role the invoker needs to have.
        /// </param>
        private void CheckInvokerCanPerformAction(User invoker, Role requiredRole)
        {
            var participatingEntityId = GetInvokerRequiredEntityId(requiredRole);

            var hasValidRole = GetApprovalAccounts(
                requiredRole,
                Account.Group.Id,
                participatingEntityId).Select(account => account.User).Contains(invoker);
            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets the participating entity an invoker needs to perform an action.
        /// </summary>
        /// <param name="requiredRole">The role that the invoker needs to have.</param>
        /// <returns>ID of the participating entity the invoker needs or null if the invoker does not require a participating entity.</returns>
        private int? GetInvokerRequiredEntityId(Role requiredRole)
        {
            var requiredParticipatingEntityId = (int?)User.GetParticipatingEntity().Id;
            if (requiredRole == Role.GroupManager)
            {
                requiredParticipatingEntityId = null;
            }

            return requiredParticipatingEntityId;
        }

        /// <summary>
        /// Checks if a manager needs to set an actual user type and updates it if necessary.
        /// </summary>
        /// <param name="actualUserType">The actual role for the request if the manager needs to define it.</param>
        private void ManagerUpdateAccountUserType(Role? actualUserType)
        {
            if (ManagerNeedsToSetActualUserType())
            {
                if (actualUserType == null)
                {
                    throw new ArgumentException("Actual role needs to be defined.");
                }

                Account.Role = GetNatoOrLimitedRole(User.Nationality, actualUserType.Value);
            }
        }

        /// <summary>
        /// Checks to see if a HoD approved the request to verify that they were able to set an actual user type.
        /// </summary>
        /// <returns>True if a manager needs to set a user type, false if a HoD set a user type.</returns>
        private bool ManagerNeedsToSetActualUserType()
        {
            return Account.Approved == false;
        }
    }
}
