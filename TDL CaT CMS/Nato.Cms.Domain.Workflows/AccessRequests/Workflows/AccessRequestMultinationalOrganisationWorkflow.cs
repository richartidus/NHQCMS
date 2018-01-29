using System.Collections.Generic;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for <see cref="Statuses.MultinationalOrganisation"/> users.
    /// </summary>
    public class AccessRequestMultinationalOrganisationWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestMultinationalOrganisationWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestMultinationalOrganisationWorkflow(UnitOfWork unitOfWork, IUrlService urlService, IMailHandler mailHandler, Account account = null)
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

            if (accessRequest.GroupId.HasValue && accessRequest.MultinationalOrganisationId.HasValue)
            {
                var targetGroup = unitOfWork.GetRepository<Group>().Get(accessRequest.GroupId.Value);
                var targetMultinationalOrganisation = unitOfWork.GetRepository<MultinationalOrganisation>().Get(accessRequest.MultinationalOrganisationId.Value);

                allowedRoles.AddRange(GetAvailableRoles(targetGroup, targetMultinationalOrganisation));
            }

            return allowedRoles;
        }

        /// <summary>
        /// Returns the <see cref="AccountRole"/>s available for requesting for the work flow.
        /// </summary>
        /// <param name="targetGroup">The current access request <see cref="Group"/>.</param>
        /// <param name="documentOwner">The current access request <see cref="DocumentOwner"/>.</param>
        /// <returns>The roles<see cref="AccountRole"/>s that a user can request access for.</returns>
        public static IEnumerable<AccountRole> GetAvailableRoles(Group targetGroup, DocumentOwner documentOwner)
        {
            var allowedRoles = new List<AccountRole> { AccountRole.HeadOfDelegation };

            if (targetGroup.HasActiveHeadOfDelegation(documentOwner))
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
            return GetAvailableRoles(account.Group, account.User.GetParticipatingEntity());
        }

        /// <summary>
        /// Gets the default <see cref="AccountStatus"/> for the access request.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> the <see cref="Account"/> is for.</param>
        /// <returns>The default <see cref="AccountStatus"/> for the access request.</returns>
        protected override AccountStatus GetDefaultAccountStatus(Group group)
        {
            var status = AccountStatus.AwaitingApproval;

            // If no Head of Delegations exist, the account request will go to Group Manager instead.
            if (group.HasActiveHeadOfDelegation(RequestUser.GetParticipatingEntity()) == false)
            {
                status = AccountStatus.AwaitingActivation;
            }

            return status;
        }
    }
}
