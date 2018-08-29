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
                .Where(workflow => workflow.State != DgwmWorkflowState.Closed);

            var globalCmsRoleUsers = UnitOfWork.GetRepository<CmsGlobalRole>()
                .UnderlyingDbSet()
                .Where(role => role.Role != GlobalRole.iHubPublishing)
                .ToList();

            foreach (var workflow in workflows)
            {
                var reviewLinesToUpdate = workflow.ReviewerLines;

                if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.DeputyDirector).Reviewer != null)
                {
                    if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.DeputyDirector).Reviewer.Id != globalCmsRoleUsers.Single(role => role.Role == GlobalRole.DeputyDirector).User.Id)
                    {
                        reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.DeputyDirector).Reviewer = globalCmsRoleUsers.Single(role => role.Role == GlobalRole.DeputyDirector).User;
                    }
                }

                if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.NationalCoViceChairman).Reviewer != null)
                {
                    if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.NationalCoViceChairman).Reviewer.Id != globalCmsRoleUsers.Single(role => role.Role == GlobalRole.NationalCoViceChairman).User.Id)
                    {
                        reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.NationalCoViceChairman).Reviewer = globalCmsRoleUsers.Single(role => role.Role == GlobalRole.NationalCoViceChairman).User;
                    }
                }

                if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.Director).Reviewer != null)
                {
                    if (reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.Director).Reviewer.Id != globalCmsRoleUsers.Single(role => role.Role == GlobalRole.Director).User.Id)
                    {
                        reviewLinesToUpdate.Single(line => line.ReviewerType == DgwmReviewerType.Director).Reviewer = globalCmsRoleUsers.Single(role => role.Role == GlobalRole.Director).User;
                    }
                }

                workflow.ReviewerLines = reviewLinesToUpdate;

                Save(workflow);
            }
        }
    }
}
