using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Work flow for dealing with access requests for <see cref="Statuses.Industry"/> users.
    /// </summary>
    public class AccessRequestIndustryWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestIndustryWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestIndustryWorkflow(
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
            : base(unitOfWork, urlService, mailHandler, account)
        {
        }

        /// <summary>
        /// Returns the roles available for requesting for the workflow.
        /// </summary>
        /// <returns>The roles that a user can request access for.</returns>
        public static IEnumerable<Role> GetAvailableRoles()
        {
            return new Role[] { Role.NatoUser };
        }

        /// <summary>
        /// Stores a new <see cref="Account"/> for a new user in the database ready for approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="Account"/> for.</param>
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
        /// <param name="user">The user to create the <see cref="Account"/> for.</param>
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
            var usersToNotify = RetrieveUsersForNotification();

            if (!usersToNotify.Any())
            {
                NotifyGroupManagerIfNoHod(Account.Group, User.Nationality);
            }

            foreach (var user in usersToNotify)
            {
                _notificationService.SendNotification(
                     user,
                     Account.Group,
                     Notification.Categories.Action,
                     string.Format(
                         "A new access request for the group {0} has been submitted by {1} {2}.",
                         Account.Group.Name,
                         User.FirstName,
                         User.LastName),
                     "User",
                     "Pending");
            }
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
                _notificationService.SendNotification(
                    userToNotify,
                    Account.Group,
                    Notification.Categories.Action,
                    $"A Head of Delegation has approved {User.FirstName} {User.LastName}'s access request for the group {Account.Group.Name}. A manager must now activate or reject the access request.",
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
            Account.Activated = true;

            if (!UserHasMembershipAccount())
            {
                CreateCreationToken();
            }
            else
            {
                ActivateAccount();
            }

            UnitOfWork.GetRepository<User>().Save(User);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        protected override Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            var requestedGroup = default(Group);
            if (request.GroupId != null)
            {
                requestedGroup = UnitOfWork.GetRepository<Group>().Get((int)request.GroupId);
            }
            else
            {
                throw new ArgumentException("Could not obtain the requested group.");
            }

            var account = new Account
            {
                User = User,
                Group = requestedGroup,
                Role = GetNatoOrLimitedRole(request),
                Status = GetPendingStatus(request, requestedGroup),
                RequestReason = request.Reason,
                RecieveEmailNotifications = true
            };

            return account;
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and access request.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns><see cref="Account.AccountStatus.AwaitingApproval"/>, as only HoD users can approve Industry users.</returns>
        /// <remarks>If no HoD exists in the group, the Group Manager is notified.</remarks>
        protected override Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group)
        {
            return Account.AccountStatus.AwaitingApproval;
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

                Account.Role = GetNatoOrLimitedRole(User.Nationality, (Role)actualUserType);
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

        /// <summary>
        /// Retrieve the users that are to be sent notifications.
        /// </summary>
        /// <returns>The users that are to be sent notification in regards to the access request.</returns>
        private IEnumerable<User> RetrieveUsersForNotification()
        {
            var users = default(IEnumerable<User>);
            switch (Account.Status)
            {
                case Account.AccountStatus.AwaitingApproval:
                    users = Account.Group.GetHeadOfDelegations(Account.User.GetParticipatingEntity());
                    break;
                case Account.AccountStatus.AwaitingActivation:
                    users = Account.Group.GetGroupManagers();
                    break;
                default:
                    throw new InvalidAccountStatusException("Account is not in the required state.");
            }

            return users;
        }

        /// <summary>
        /// Notify the Group Manager for a group that a user exists that cannot currently be approved.
        /// </summary>
        /// <param name="group">Group to notify group managers for.</param>
        /// <param name="documentOwner">Document Owner entity that the user is a member of.</param>
        private void NotifyGroupManagerIfNoHod(Group group, DocumentOwner documentOwner)
        {
            if (!group.HasActiveHod(documentOwner))
            {
                var groupManagers = group.GetGroupManagers();
                foreach (var groupManager in groupManagers)
                {
                    _notificationService.SendNotification(
                        groupManager,
                        group,
                        Notification.Categories.Action,
                        $"{User.FirstName} {User.LastName}, of the participating entity {User.GetParticipatingEntity()}, has requested access for the group {group.Name}. No Head of Delegation users exists to approve the user. To " +
                            $"approve the user, please add a suitable Head of Delegation.",
                        "User",
                        "Pending");
                }
            }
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
            var participatingEntityId = invoker.GetParticipatingEntity().Id;

            var hasValidRole = GetApprovalAccounts(
                requiredRole,
                Account.Group,
                participatingEntityId).Select(account => account.User).Contains(invoker);
            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="userType">The role the user needs to be able to approve this request.</param>
        /// <param name="group">Group the user needs to be in.</param>
        /// <param name="participatingEntityId">ID of participating entity the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        private IEnumerable<Account> GetApprovalAccounts(Role userType, Group group, int? participatingEntityId = null)
        {
            var accounts = UnitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == group.Id
                    && account.Role == userType
                    && account.Status == Account.AccountStatus.Activated);

            if (userType == Role.NatoHeadOfDelegation || userType == Role.LimitedHeadOfDelegation)
            {
                accounts = accounts.Where(account => account.User.GetParticipatingEntity().Id == participatingEntityId);
            }

            return accounts;
        }
    }
}
