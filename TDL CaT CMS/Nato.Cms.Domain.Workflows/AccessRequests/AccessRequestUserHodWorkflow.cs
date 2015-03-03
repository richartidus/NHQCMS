using System;
using System.Collections.Generic;
using System.Linq;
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
    public class AccessRequestUserHodWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Creates a new work flow to handle access requests for standard users.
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
        public AccessRequestUserHodWorkflow(INatoRankTitleRepository rankTitleRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IGroupRepository groupRepository, IUrlService urlService, IMailHandler mailHandler,
            Account account = null)
            : base(
                rankTitleRepository, participatingEntityRepository, userRepository, accountRepository,
                notificationRepository, groupRepository, urlService, mailHandler, account) { }

        /// <summary>
        /// Stores an access request in the database ready for approval.
        /// </summary>
        public override void CreateRequest(IAccessRequest request)
        {
            User = GetUserFromRequest(request);
            UserRepository.Save(User);

            Account = GetAccountFromRequestAndUser(request);
            AccountRepository.Save(Account);
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public override void NotifySubmission()
        {
            var usersToNotify = default(List<User>);

            switch (Account.Status)
            {
                case Account.AccountStatus.AwaitingApproval:
                    usersToNotify = GetApprovalAccounts(Account.Roles.HeadOfDelegation, Account.Group.Id, User.Nationality.Id)
                        .Select(account => account.User).ToList();
                    break;
                case Account.AccountStatus.AwaitingActivation:
                    usersToNotify = GetApprovalAccounts(Account.Roles.Manager, Account.Group.Id)
                        .Select(account => account.User).ToList();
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
                NotificationService.CreateNotification(NotificationRepository, MailHandler, UrlService,
                    user, Notification.Categories.Action,
                    String.Format("A new access request for the group {0} has been submitted by {1} {2}.",
                        Account.Group.Name, User.FirstName, User.LastName),
                    "User", "Pending");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="userType">The role the user needs to be able to approve this request.</param>
        /// <param name="groupId">ID of the group the user needs to be in.</param>
        /// <param name="nationId">ID of nation the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        private IEnumerable<Account> GetApprovalAccounts(Account.Roles userType, int groupId, int? nationId = null)
        {
            var accounts = AccountRepository.Get(account =>
                account.Group.Id == groupId
                && account.Role == userType
                && account.Status == Account.AccountStatus.Activated);

            if (userType == Account.Roles.HeadOfDelegation)
            {
                accounts = accounts.Where(account => account.User.Nationality.Id == nationId);
            }

            return accounts;
        }

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        public override void Approve(User invoker, Account.Roles actualRole)
        {
            CheckInvokerCanPerformAction(invoker, Account.Roles.HeadOfDelegation);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingApproval);

            Account.Role = actualRole;
            Account.Approved = true;
            Account.Status = Account.AccountStatus.AwaitingActivation;
            AccountRepository.Save(Account);

            var usersToNotify = GetApprovalAccounts(Account.Roles.Manager, Account.Group.Id)
                .Select(account => account.User);
            foreach (var userToNotify in usersToNotify)
            {
                NotificationService.CreateNotification(NotificationRepository, MailHandler, UrlService,
                    userToNotify, Notification.Categories.Action,
                    String.Format(
                        "A Head of Delegation has approved {0} {1}'s access request for the group {2}. " +
                        "A manager must now activate or reject the access request.",
                        User.FirstName, User.LastName, Account.Group.Name),
                    "User", "Pending");
            }
        }

        /// <summary>
        /// Checks if the passed user can approve or activate the request.
        /// </summary>
        /// <param name="invoker">The user performing the action.</param>
        /// <param name="requiredRole">The role the invoker needs to have.</param>
        /// <returns>True if user can perform action, false otherwise.</returns>
        private void CheckInvokerCanPerformAction(User invoker, Account.Roles requiredRole)
        {
            var requiredNationalityId = GetInvokerRequiredNationalityId(requiredRole);

            var hasValidRole = GetApprovalAccounts(requiredRole, Account.Group.Id,
                requiredNationalityId).Select(account => account.User).Contains(invoker);
            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets the nationality an invoker needs to perform an action.
        /// </summary>
        /// <param name="requiredRole">The role that the invoker needs to have.</param>
        /// <returns>ID of the nationality the invoker needs or null if the invoker does not require a nationality.</returns>
        private int? GetInvokerRequiredNationalityId(Account.Roles requiredRole)
        {
            var requiredNationalityId = (int?)User.Nationality.Id;
            if (requiredRole == Account.Roles.Manager)
            {
                requiredNationalityId = null;
            }

            return requiredNationalityId;
        }

        /// <summary>
        /// Checks if the request account has the passed status.
        /// </summary>
        /// <param name="requiredStatus">The status the account needs to have.</param>
        /// <returns>True if account has status, false otherwise.</returns>
        private void CheckAccountHasStatus(Account.AccountStatus requiredStatus)
        {
            if (Account.Status != requiredStatus)
            {
                throw new InvalidAccountStatusException("Account does not have the required status.");
            }
        }

        /// <summary>
        /// Activates a users account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public override void Activate(User invoker, Account.Roles? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker, Account.Roles.Manager);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingActivation);

            ManagerUpdateAccountUserType(actualRole);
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
        /// Checks if the user has Membership login credentials or not.
        /// </summary>
        /// <returns>True if user has login credentials or not.</returns>
        private bool UserHasMembershipAccount()
        {
            return (User.AspNetMembershipId != null);
        }

        /// <summary>
        /// Sets an accounts status to activated and creates a notification for the user of the account.
        /// </summary>
        private void ActivateAccount()
        {
            NotificationService.CreateNotification(NotificationRepository, MailHandler, UrlService,
                User, Notification.Categories.Information,
                String.Format("Your request for access to the {0} group has been approved and activated. " +
                    "You can now access the group in the CMS.",
                    Account.Group.Name),
                "Group", "Manage/" + Account.GroupId);

            Account.Status = Account.AccountStatus.Activated;
        }

        /// <summary>
        /// Generates a token the user can use to create a Membership account and emails it to them.
        /// Also updates account status to awaiting user creation.
        /// </summary>
        private void CreateCreationToken()
        {
            var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            User.CreationToken = creationToken;

            var creationLink = UrlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = creationToken });
            var email = MailHandler.NewMailMessageFromSystem(User.Email, User.AdditionalEmail);
            email.Subject = "Activate CMS Account";
            email.Body = String.Format(
                "Your request for access to the {0} group has been activated. " +
                "You can finish creating your account using the following link: {1}",
                Account.Group.Name, creationLink
            );
            MailHandler.SendMessage(email);

            Account.Status = Account.AccountStatus.AwaitingUserCreation;
        }

        /// <summary>
        /// Checks if a manager needs to set an actual user type and updates it if necessary.
        /// </summary>
        /// <param name="actualUserType">The actual role for the request if the manager needs to define it.</param>
        private void ManagerUpdateAccountUserType(Account.Roles? actualUserType)
        {
            if (ManagerNeedsToSetActualUserType())
            {
                if (actualUserType == null)
                {
                    throw new ArgumentException("Actual role needs to be defined.");
                }

                Account.Role = (Account.Roles)actualUserType;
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
