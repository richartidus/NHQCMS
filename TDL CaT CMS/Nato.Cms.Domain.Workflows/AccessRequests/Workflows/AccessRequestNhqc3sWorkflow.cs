using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for <see cref="SupportStaff"/> users.
    /// </summary>
    public class AccessRequestNhqc3sWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestNhqc3sWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNhqc3sWorkflow(UnitOfWork unitOfWork, IUrlService urlService, IMailHandler mailHandler, Account account = null)
            : base(unitOfWork, urlService, mailHandler, account)
        {
        }

        /// <summary>
        /// Returns the <see cref="AccountRole"/>s available for requesting for the work flow.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="accessRequest">The current access request.</param>
        /// <returns>The roles<see cref="AccountRole"/>s that a user can request access for.</returns>
        public static IEnumerable<AccountRole> GetAvailableRoles(UnitOfWork unitOfWork, IAccessRequestViewModel accessRequest)
        {
            var allowedRoles = new List<AccountRole>();

            if (accessRequest.AssociatedBodyId.HasValue)
            {
                var targetSupportStaff = unitOfWork.GetRepository<SupportStaff>().Get(accessRequest.AssociatedBodyId.Value);
                var targetGroup = unitOfWork.GetRepository<Group>().GetBySupportStaff(targetSupportStaff);

                allowedRoles.AddRange(GetAvailableRoles(targetGroup));
            }

            return allowedRoles;
        }

        /// <summary>
        /// Returns the <see cref="AccountRole"/>s available for requesting for the work flow.
        /// </summary>
        /// <param name="targetGroup">The current access request <see cref="Group"/>.</param>
        /// <returns>The roles<see cref="AccountRole"/>s that a user can request access for.</returns>
        public static IEnumerable<AccountRole> GetAvailableRoles(Group targetGroup)
        {
            var allowedRoles = new List<AccountRole> { AccountRole.GroupManager };

            if (targetGroup.HasActiveGroupManager())
            {
                allowedRoles.Add(AccountRole.User);
            }

            return allowedRoles;
        }

        /// <summary>
        /// Returns the <see cref="AccountRole"/>s available for requesting for the work flow.
        /// </summary>
        /// <param name="account">The current access request account.</param>
        /// <returns>The roles<see cref="AccountRole"/>s that a user can request access for.</returns>
        public override IEnumerable<AccountRole> GetAvailableRoles(Account account)
        {
            return GetAvailableRoles(account.Group);
        }

        /// <summary>
        /// Marks an <see cref="Account"/> as approved by a <see cref="AccountRole.HeadOfDelegation"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.AwaitingActivation"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> of the access request to use.</param>
        public override void Approve(User invoker, AccountRole actualRole)
        {
            throw new NotSupportedException("Requests to NHQC3S cannot be approved, only activated.");
        }

        /// <summary>
        /// Marks an <see cref="Account"/> as activated by a <see cref="AccountRole.GroupManager"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.Activated"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">
        /// The actual <see cref="AccountRole"/> of the access request to use.
        /// (Only required if the <see cref="Account"/> has skipped <see cref="AccountRole.HeadOfDelegation"/> approval).
        /// </param>
        public override void Activate(User invoker, AccountRole? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker);
            CheckAccountStatus(AccountStatus.AwaitingActivation);

            // Validate the account role provided by the Group Manager.
            CheckAccountRole(actualRole);

            // Set the account role.
            RequestAccount.Role = actualRole.Value;

            // Activate the account.
            ActivateAccount(invoker);

            // If this is a Group Manager account...
            if (RequestAccount.Role == AccountRole.GroupManager)
            {
                // Which is the first for this group....
                var groupManagers = RequestAccount.Group.GetActiveGroupManagers();
                if (groupManagers.Count() == 1 && groupManagers.Single() == RequestAccount)
                {
                    // Fetch the accounts that are awaiting activation, as this account can now activate them instead first.
                    var accountsToUpdate = RequestAccount.Group.Accounts
                        .Where(account =>
                            account.Status == AccountStatus.AwaitingActivation);

                    // Notify their activators that they are awaiting activation.
                    foreach (var account in accountsToUpdate)
                    {
                        NotifySubmission(account);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the default <see cref="AccountStatus"/> for the access request.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> the <see cref="Account"/> is for.</param>
        /// <returns>The default <see cref="AccountStatus"/> for the access request.</returns>
        protected override AccountStatus GetDefaultAccountStatus(Group group)
        {
            return AccountStatus.AwaitingActivation;
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> requesting access.</param>
        protected override void NotifySubmission(Account account)
        {
            var usersToNotify = GetUsersThatCanAdvanceRequest();

            foreach (var user in usersToNotify)
            {
                NotificationService.SendNotification(
                    user,
                    account.Group,
                    Notification.Categories.Action,
                    $"A new access request to {account.Group.Name} has been submitted by {account.User.FullName}.",
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Checks if the <see cref="User"/> can activate the access request.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the action.</param>
        private void CheckInvokerCanPerformAction(User invoker)
        {
            if (GetUsersThatCanAdvanceRequest().Contains(invoker) == false)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets a list of <see cref="User"/>s that can advance the access request.
        /// </summary>
        /// <returns>List of Group Managers for the account's group, or a list of Super Users if there are no group managers.</returns>
        private IEnumerable<User> GetUsersThatCanAdvanceRequest()
        {
            var usersThatCanAdvance = RequestAccount.Group.GetActiveGroupManagers().Select(account => account.User);

            // If there are no existing Group Managers to perform the action, use Super Users instead.
            if (usersThatCanAdvance.Any() == false)
            {
                usersThatCanAdvance = UnitOfWork.GetRepository<User>().GetSuperUsers().ToList();
            }

            return usersThatCanAdvance;
        }
    }
}
