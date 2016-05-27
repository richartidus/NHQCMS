using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using System.Collections.Generic;
using System.Linq;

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

        public override void Activate(User invoker, Role? actualRole = default(Role?))
        {
            throw new NotImplementedException();
        }

        public override void Approve(User invoker, Role actualRole)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Stores an access request in the database ready for approval.
        /// </summary>
        public override void CreateRequest(IAccessRequest request)
        {
            User = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(User);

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
    }
}
