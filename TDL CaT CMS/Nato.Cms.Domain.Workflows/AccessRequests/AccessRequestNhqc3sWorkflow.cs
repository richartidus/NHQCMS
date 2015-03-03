using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestNhqc3sWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Creates a new work flow to handle access requests for NHQC3S users.
        /// </summary>
        /// <param name="rankTitleRepository">Repository to access rank/title data.</param>
        /// <param name="participatingEntityRepository">Repository to access participating entity data.</param>
        /// <param name="userRepository">Repository to access user data.</param>
        /// <param name="accountRepository">Repository to access account data.</param>
        /// <param name="notificationRepository">Repository to access notification data.</param>
        /// <param name="groupRepository">Repository to access group data.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNhqc3sWorkflow(INatoRankTitleRepository rankTitleRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IGroupRepository groupRepository, IUrlService urlService, IMailHandler mailHandler,
            Account account = null)
            : base(
                rankTitleRepository, participatingEntityRepository, userRepository, accountRepository,
                notificationRepository, groupRepository, urlService, mailHandler, account) { }

        public override void CreateRequest(IAccessRequest request)
        {
            User = GetUserFromRequest(request);
            UserRepository.Save(User);

            Account = GetAccountFromRequestAndUser(request);
            AccountRepository.Save(Account);
        }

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
                NotificationService.CreateNotification(NotificationRepository, MailHandler, UrlService,
                    user, Notification.Categories.Action,
                    String.Format("A new access request to the support staff group {0} has been submitted by {1} {2}.",
                        Account.Group.SupportStaff.Name, User.FirstName, User.LastName),
                    "User", "Pending");
            }
        }

        private IEnumerable<Account> GetActiveSuperUserAccounts()
        {
            var accounts = AccountRepository.Get(account =>
                account.User.SuperUser == true
                && account.Status == Account.AccountStatus.Activated);

            return accounts;
        }

        private IEnumerable<Account> GetSupportStaffAccounts(SupportStaff supportStaff)
        {
            var group = GetGroupForSupportStaff(supportStaff);

            var accounts = AccountRepository.Get(account =>
                account.Group.Id == group.Id
                && account.User.AssociatedBody.Id == supportStaff.Id
                && account.Role == Account.Roles.Manager
                && account.Status == Account.AccountStatus.Activated);

            return accounts;
        }

        private Group GetGroupForSupportStaff(SupportStaff supportStaff)
        {
            return GroupRepository.Get(group => group.SupportStaff.Id == supportStaff.Id).First();
        }

        public override void Approve(User invoker, Account.Roles actualRole)
        {
            throw new InvalidOperationException("Requests to NHQC3S cannot be approved, only activated.");
        }

        public override void Activate(User invoker, Account.Roles? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingActivation);

            Account.Activated = true;

            if (!UserHasMembershipAccount())
            {
                CreateCreationToken();
            }
            else
            {
                ActivateAccount();
            }

            UserRepository.Save(User);
            AccountRepository.Save(Account);
        }

        /// <summary>
        /// Checks if the passed user can activate the request.
        /// </summary>
        /// <param name="invoker">The user performing the action.</param>
        /// <returns>True if user can perform action, false otherwise.</returns>
        private void CheckInvokerCanPerformAction(User invoker)
        {
            var hasValidRole = false;
            var supportStaffUsers = GetSupportStaffAccounts(Account.Group.SupportStaff).Select(account => account.User).ToList();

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
    }
}
