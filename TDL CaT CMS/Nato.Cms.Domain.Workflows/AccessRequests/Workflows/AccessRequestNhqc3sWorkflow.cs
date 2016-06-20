using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestNhqc3sWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Creates a new work flow to handle access requests for NHQC3S users.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNhqc3sWorkflow(
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
            : base(unitOfWork, urlService, mailHandler, account)
        {
        }

        /// <summary>
        /// Stores an access request to a support staff group in the system.
        /// </summary>
        /// <param name="request">The access request to store.</param>
        public override void CreateRequest(IAccessRequest request)
        {
            var user = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(user);

            CreateRequestForExistingUser(request, user);
        }

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="Account"/> for.</param>
        public override void CreateRequestForExistingUser(IAccessRequest request, User user)
        {
            User = user;

            Account = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Notifies support staff members that a request has been sent to join their support group.
        /// Notifies super users if a support staff group has no members.
        /// </summary>
        public override void NotifySubmission()
        {
            var usersToNotify = GetSupportStaffAccounts(Account.Group.SupportStaff)
                .Select(account => account.User).ToList();

            if (!usersToNotify.Any())
            {
                usersToNotify = GetActiveSuperUserAccounts()
                    .Select(account => account.User).Distinct().ToList();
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
                    Account.Group,
                    Notification.Categories.Action,
                    string.Format(
                        "A new access request to the support staff group {0} has been submitted by {1} {2}.",
                        Account.Group.SupportStaff.Name,
                        User.FirstName,
                        User.LastName),
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Gets a list of accounts where the user is a super user.
        /// </summary>
        /// <returns>List of accounts with a super user.</returns>
        private IEnumerable<Account> GetActiveSuperUserAccounts()
        {
            var accounts = UnitOfWork.GetRepository<Account>().Get(
                account =>
                    account.User.SuperUser
                    && account.Status == Account.AccountStatus.Activated);

            return accounts;
        }

        /// <summary>
        /// Gets active accounts that belong to a support staff group.
        /// </summary>
        /// <param name="supportStaff">The support staff group to get the accounts for.</param>
        /// <returns>List of accounts for the support staff group.</returns>
        private IEnumerable<Account> GetSupportStaffAccounts(SupportStaff supportStaff)
        {
            var group = GetGroupForSupportStaff(supportStaff);

            var accounts = UnitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == group.Id
                    && account.User.AssociatedBody.Id == supportStaff.Id
                    && account.Role == Role.GroupManager
                    && account.Status == Account.AccountStatus.Activated);

            return accounts;
        }

        /// <summary>
        /// Gets the group a support staff group works for.
        /// </summary>
        /// <param name="supportStaff">The support staff group to get the group of.</param>
        /// <returns>The support staffs group.</returns>
        private Group GetGroupForSupportStaff(SupportStaff supportStaff)
        {
            return UnitOfWork.GetRepository<Group>().GetBySupportStaff(supportStaff);
        }

        /// <summary>
        /// Throws an exception (NHQC3S accounts can only be activated).
        /// </summary>
        /// <param name="invoker">Only here to match signature of overridden method.</param>
        /// <param name="actualRole">Only here to match signature of overridden method.</param>
        public override void Approve(User invoker, Role actualRole)
        {
            throw new InvalidOperationException("Requests to NHQC3S cannot be approved, only activated.");
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and entity ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        protected override Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group)
        {
            var nation = UnitOfWork.GetRepository<Nation>().Get(request.NationId);
            var status = Account.AccountStatus.AwaitingApproval;
            if (RequestIsForSupportStaff(request) || !group.HasActiveHod(nation))
            {
                status = Account.AccountStatus.AwaitingActivation;
            }

            return status;
        }

        /// <summary>
        /// Activates the request to a NHQC3S support staff group.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role the users account should have.</param>
        public override void Activate(User invoker, Role? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingActivation);

            if (actualRole.HasValue)
            {
                Account.Role = actualRole.Value;
            }

            Account.Activated = true;

            var supportStaffGroupAccounts = new List<Account>();
            supportStaffGroupAccounts.Add(Account);

            CreateAccountsForOtherGroupsManagedBySupportStaff(supportStaffGroupAccounts);

            if (!UserHasMembershipAccount())
            {
                CreateCreationToken();
                SetStatusOfAccounts(supportStaffGroupAccounts, Account.AccountStatus.AwaitingUserCreation);
            }
            else
            {
                ActivateAccount();
                SetStatusOfAccounts(supportStaffGroupAccounts, Account.AccountStatus.Activated);
            }

            UnitOfWork.GetRepository<User>().Save(User);
            SaveAccounts(supportStaffGroupAccounts);
        }

        /// <summary>
        /// Saves the accounts in the database
        /// </summary>
        /// <param name="accounts">Accounts to save</param>
        private void SaveAccounts(List<Account> accounts)
        {
            var accountRepository = UnitOfWork.GetRepository<Account>();

            foreach (var account in accounts)
            {
                accountRepository.Save(account);
            }
        }

        /// <summary>
        /// Helper method that sets all the accounts in the list to given status
        /// </summary>
        /// <param name="accounts">Accounts to change status of</param>
        /// <param name="status">Status to change to</param>
        private static void SetStatusOfAccounts(List<Account> accounts, Account.AccountStatus status)
        {
            foreach (var account in accounts)
            {
                account.Status = status;
            }
        }

        /// <summary>
        /// Creates accounts for other groups that our managed by the support staff the user is joining
        /// </summary>
        /// <param name="supportStaffGroupAccounts"></param>
        private void CreateAccountsForOtherGroupsManagedBySupportStaff(List<Account> supportStaffGroupAccounts)
        {
            var groupsManagedBySupportStaff =
                UnitOfWork.GetRepository<Group>().Get(g => g.SupportStaff.Id == Account.Group.SupportStaff.Id).ToList();
            groupsManagedBySupportStaff.Remove(Account.Group);

            foreach (var group in groupsManagedBySupportStaff)
            {
                var account = new Account
                {
                    User = User,
                    Group = group,
                    Role = Role.GroupManager,
                    Status = Account.AccountStatus.AwaitingSupportStaffActivation,
                    RecieveEmailNotifications = true,
                    Approved = true
                };
                supportStaffGroupAccounts.Add(account);
            }
        }

        /// <summary>
        /// Checks if the passed user can activate the request.
        /// </summary>
        /// <param name="invoker">
        /// The user performing the action.
        /// </param>
        private void CheckInvokerCanPerformAction(User invoker)
        {
            var hasValidRole = false;
            var supportStaffUsers =
                GetSupportStaffAccounts(Account.Group.SupportStaff).Select(account => account.User).ToList();

            if (!supportStaffUsers.Any())
            {
                hasValidRole = true;
            }
            else if (supportStaffUsers.Contains(invoker))
            {
                hasValidRole = true;
            }

            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        protected override Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            var requestedGroup = default(Group);

            if (RequestIsForSupportStaff(request))
            {
                requestedGroup =
                    UnitOfWork.GetRepository<Group>()
                        .Get(group => group.SupportStaff.Id == request.AssociatedBodyId)
                        .First();
            }
            else if (request.GroupId.HasValue)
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
    }
}
