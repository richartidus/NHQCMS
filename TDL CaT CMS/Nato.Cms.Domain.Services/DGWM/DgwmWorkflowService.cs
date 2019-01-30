using System;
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
        /// Service for interaction with <see cref="DgwmWorkflowReviewLine"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowReviewLineService _reviewLineService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="reviewLineService">Service for interaction with <see cref="DgwmWorkflowReviewLine"/> entities.</param>
        public DgwmWorkflowService(
            UnitOfWork unitOfWork,
            IDgwmWorkflowReviewLineService reviewLineService)
            : base(unitOfWork)
        {
            _reviewLineService = reviewLineService
                ?? throw new ArgumentNullException(nameof(reviewLineService), "Cannot be null");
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

            using (var transaction = Repository.BeginTransaction())
            {
                foreach (var workflow in workflows)
                {
                    var reviewLinesToUpdate = workflow.ReviewerLines;

                    UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.DeputyDirector, GlobalRole.DeputyDirector);
                    UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.NationalCoViceChairman, GlobalRole.NationalCoViceChairman);
                    UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.Director, GlobalRole.Director);
                    UpdateReviewGlobalRoles(globalCmsRoleUsers, reviewLinesToUpdate, DgwmReviewerType.Dgims, GlobalRole.Dgims);

                    workflow.ReviewerLines = reviewLinesToUpdate;

                    Save(workflow);
                }

                transaction.Commit();
            }
        }

        /// <summary>
        /// Method for removing a <see cref="DgwmWorkflowReviewLine"/> from a <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="reviewLineToRemove">The <see cref="DgwmWorkflowReviewLine"/> to remove.</param>
        public void RemoveReviewLineFromWorkflow(DgwmWorkflowReviewLine reviewLineToRemove)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var workflow = reviewLineToRemove.Workflow;
                    if (reviewLineToRemove.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing)
                    {
                        workflow.NextReviewer(true);
                    }

                    workflow.ReviewerLines.Remove(reviewLineToRemove);
                    UnitOfWork.GetRepository<DgwmWorkflowReviewLine>().Delete(reviewLineToRemove.Id);
                    workflow.UpdateReviewLineOrder();
                    Repository.Save(workflow);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Method for removing all given <see cref="DgwmWorkflowReviewLine"/>(s) from the <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="reviewLinesToRemove">The <see cref="DgwmWorkflowReviewLine"/>(s) to remove.</param>
        public void RemoveAllReviewLinesFromWorkflow(IEnumerable<DgwmWorkflowReviewLine> reviewLinesToRemove)
        {
            foreach (var reviewLine in reviewLinesToRemove)
            {
                using (var transaction = Repository.BeginTransaction())
                {
                    try
                    {
                        var workflow = reviewLine.Workflow;
                        if (reviewLine.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing)
                        {
                            workflow.NextReviewer(true);
                        }

                        workflow.ReviewerLines.Remove(reviewLine);
                        UnitOfWork.GetRepository<DgwmWorkflowReviewLine>().Delete(reviewLine.Id);
                        workflow.UpdateReviewLineOrder();
                        Repository.Save(workflow);
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Method for deleting a workflow.
        /// </summary>
        /// <param name="workflow">The workflow to delete.</param>
        public void CancelReview(DgwmWorkflow workflow)
        {
            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    workflow.Document.Revisions.First().SetToDraft();
                    UnitOfWork.GetRepository<ImsDocument>().Save(workflow.Document);
                    Repository.Delete(workflow.Id);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Method for updating the global cms roles for workflows.
        /// </summary>
        /// <param name="globalCmsRoleUsers">The global role users.</param>
        /// <param name="reviewLinesToUpdate">The review lines to update.</param>
        /// <param name="reviewerType">The reviewer type.</param>
        /// <param name="globalRole">The global role.</param>
        private void UpdateReviewGlobalRoles(
            List<CmsGlobalRole> globalCmsRoleUsers,
            ICollection<DgwmWorkflowReviewLine> reviewLinesToUpdate,
            DgwmReviewerType reviewerType,
            GlobalRole globalRole)
        {
            var reviewLineForRole = reviewLinesToUpdate.SingleOrDefault(line => line.ReviewerType == reviewerType);

            // Reviewers can be removed from roles, so only update if the line has a reviewer assigned.
            if (reviewLineForRole?.Reviewer != null)
            {
                var user = UnitOfWork.GetRepository<User>().Get(globalCmsRoleUsers.Single(role => role.Role == globalRole).UserId.Value);
                reviewLineForRole.Reviewer = user;
            }
        }
    }
}
