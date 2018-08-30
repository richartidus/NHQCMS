using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.DGWM
{
    /// <summary>
    /// Service for interaction with <see cref="DgwmWorkflow"/> entities.
    /// </summary>
    public class DgwmWorkflowService : BaseDbEntityService<DgwmWorkflow>, IDgwmWorkflowService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public DgwmWorkflowService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Method for updating all the global cms roles in all current workflows.
        /// </summary>
        public void UpdateGlobalCmsRoles()
        {
            var workflows = GetAll()
                .Where(workflow => workflow.State != DgwmWorkflowState.Closed)
                .ToList();

            var globalCmsRoleUsers = UnitOfWork.GetRepository<CmsGlobalRole>()
                .UnderlyingDbSet()
                .Where(role => role.Role != GlobalRole.iHubPublishing)
                .ToList();

            foreach (var workflow in workflows)
            {
                var reviewLinesToUpdate = workflow.ReviewerLines;

                UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.DeputyDirector, GlobalRole.DeputyDirector);
                UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.NationalCoViceChairman, GlobalRole.NationalCoViceChairman);
                UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.Director, GlobalRole.Director);

                workflow.ReviewerLines = reviewLinesToUpdate;

                Save(workflow);
            }
        }

        private void UpdateReviewGlobalRoles(
            List<CmsGlobalRole> globalCmsRoleUsers,
            ICollection<DgwmWorkflowReviewLine> reviewLinesToUpdate,
            DgwmReviewerType reviewerType,
            GlobalRole globalRole)
        {
            if (reviewLinesToUpdate.Single(line => line.ReviewerType == reviewerType).Reviewer?.Id != globalCmsRoleUsers.Single(role => role.Role == globalRole).User.Id)
            {
                reviewLinesToUpdate.Single(line => line.ReviewerType == reviewerType).Reviewer = globalCmsRoleUsers.Single(role => role.Role == globalRole).User;
            }
        }
    }
}
