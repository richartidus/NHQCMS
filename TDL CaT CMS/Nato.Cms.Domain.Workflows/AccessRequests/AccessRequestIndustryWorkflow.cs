using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Models.Extensions;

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

        public override void NotifySubmission()
        {
            throw new NotImplementedException();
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
        /// <param name="nation">Nation that the user is a member of.</param>
        private void NotifyGroupManagerIfNoHod(Group group, Nation nation)
        {
            if (!group.HasActiveHod(nation))
            {
                var groupManagers = group.GetGroupManagers();
                foreach (var groupManager in groupManagers)
                {
                    _notificationService.SendNotification(
                        groupManager,
                        group,
                        Notification.Categories.Action,
                        $"{User.FirstName} {User.LastName}, of the nation {User.Nationality}, has requested access for the group {group.Name}. No Head of Delegation users exists to approve the user. To " +
                            $"approve the user, please add a Head of Delegation of the user's nation.",
                        "User",
                        "Pending");
                }
            }
        }
    }
}
