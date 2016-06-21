using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestNhqc3sWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestNhqc3sWorkflow"/> class.
        /// Handles access requests for NHQC3S users.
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
        /// Gets roles for access requests where <see cref="IAccessRequest.Status"/> is NATO
        /// and <see cref="IAccessRequest.OrganisationId"/> is for NHQC3S.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="request">Access request that roles are required for.</param>
        /// <returns>Allowed roles for the access request.</returns>
        public static IEnumerable<Role> GetAvailableRoles(UnitOfWork unitOfWork, IAccessRequest request)
        {
            IEnumerable<Role> allowedRoles = new List<Role>();

            if (request.AssociatedBodyId.HasValue)
            {
                var targetSupportStaffTeam = unitOfWork.GetRepository<SupportStaff>().Get(request.AssociatedBodyId.Value);
                var targetGroup = unitOfWork.GetRepository<Group>().GetBySupportStaff(targetSupportStaffTeam);

                if (targetGroup.HasActiveGroupManager())
                {
                    allowedRoles = new[] { Role.GroupManager, Role.NatoUser };
                }
                else
                {
                    allowedRoles = new[] { Role.GroupManager };
                }
            }

            return allowedRoles;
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
        /// <param name="user">User to create account for.</param>
        public override void CreateRequestForExistingUser(IAccessRequest request, User user)
        {
            User = user;

            Account = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Notifies users that can handle the access request.
        /// </summary>
        /// <remarks>
        /// Notifies group managers that a request has been sent to join their group.
        /// Notifies super users if there are no group managers.
        /// </remarks>
        public override void NotifySubmission()
        {
            NotifySubmission(Account);
        }

        /// <summary>
        /// Notifies users that can handle the access request.
        /// </summary>
        /// <param name="account">Account to notify the submission of.</param>
        /// <remarks>
        /// Notifies group managers that a request has been sent to join their group.
        /// Notifies super users if there are no group managers.
        /// </remarks>
        private void NotifySubmission(Account account)
        {
            var usersToNotify = GetUsersThatCanAdvanceRequest();

            foreach (var user in usersToNotify)
            {
                var notificationService = new NotificationService(UnitOfWork, MailHandler, UrlService);
                notificationService.SendNotification(
                    user,
                    account.Group,
                    Notification.Categories.Action,
                    $"A new access request to {account.Group.Name} has been submitted by {account.User.FullName}.",
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Throws an exception (NHQC3S accounts can only be activated).
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role the users account should have.</param>
        public override void Approve(User invoker, Role actualRole)
        {
            throw new InvalidOperationException("Requests to NHQC3S cannot be approved, only activated.");
        }

        /// <summary>
        /// Activates the request.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role the users account should have.</param>
        public override void Activate(User invoker, Role? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingActivation);

            ValidateActualRole(actualRole);
            Account.Role = actualRole.Value;

            var isFirstManager = CheckIfAccountIsFirstManager();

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

            if (isFirstManager)
            {
                UpdateExistingManagerRequests();
            }
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and entity ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>Awaiting Activation.</returns>
        /// <remarks>NHQC3S can only be awaiting activation.</remarks>
        protected override Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group)
        {
            return Account.AccountStatus.AwaitingActivation;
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
                // Adding additional group to existing user, use group ID directly.
                requestedGroup = UnitOfWork.GetRepository<Group>().Get(request.GroupId.Value);
            }
            else if (RequestIsForSupportStaff(request))
            {
                // Initial access request (for support staff, not group), get group from support staff.
                requestedGroup = UnitOfWork.GetRepository<Group>().Get().First(group =>
                    group.SupportStaff.Id == request.AssociatedBodyId);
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
        /// Ensures that the actual role passed to <see cref="Activate"/> is a valid value.
        /// </summary>
        /// <param name="actualRole">The role passed to the <see cref="Activate"/> method.</param>
        /// <exception cref="ArgumentException">Thrown if role is invalid.</exception>
        private void ValidateActualRole(Role? actualRole)
        {
            if (actualRole.HasValue == false)
            {
                throw new ArgumentException($"{nameof(actualRole)} must be provided for NHQC3S requests.", nameof(actualRole));
            }

            var allowedRoles = GetAvailableRoles(UnitOfWork, (AccessRequest)Account);
            if (allowedRoles.Contains(actualRole.Value) == false)
            {
                throw new ArgumentException($"{nameof(actualRole)} is invalid.", nameof(actualRole));
            }
        }

        /// <summary>
        /// Checks if the account is the first manager to be created in the target group.
        /// </summary>
        /// <returns>True if the account is the first manager, false otherwise.</returns>
        /// <remarks>
        /// Must be called before the account is activated and saved in the database, otherwise
        /// this will return an incorrect value.
        /// </remarks>
        private bool CheckIfAccountIsFirstManager()
        {
            return Account.Group.HasActiveGroupManager() == false;
        }

        /// <summary>
        /// Checks if the passed user can activate the request.
        /// </summary>
        /// <param name="invoker">The user performing the action.</param>
        private void CheckInvokerCanPerformAction(User invoker)
        {
            if (GetUsersThatCanAdvanceRequest().Contains(invoker) == false)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets users that can advance the access request this work flow is for.
        /// </summary>
        /// <returns>List of Group Managers for the account's group, or a list of Super Users if there are no group managers.</returns>
        private IEnumerable<User> GetUsersThatCanAdvanceRequest()
        {
            var usersThatCanAdvance = Account.Group.GetGroupManagers().ToList();

            if (usersThatCanAdvance.Any() == false)
            {
                // No existing group managers to perform action; use super users instead.
                usersThatCanAdvance = UnitOfWork.GetRepository<User>().GetSuperUsers().ToList();
            }

            return usersThatCanAdvance;
        }

        /// <summary>
        /// Update the existing requests for <see cref="Role.GroupManager"/> users to notify newly activated accounts.
        /// </summary>
        private void UpdateExistingManagerRequests()
        {
            var accountsToUpdate = UnitOfWork.GetRepository<Account>().Get(account =>
                account.Status == Account.AccountStatus.AwaitingActivation
                && account.Group.Id == Account.Group.Id);

            foreach (var account in accountsToUpdate)
            {
                NotifySubmission(account);
            }
        }
    }
}
