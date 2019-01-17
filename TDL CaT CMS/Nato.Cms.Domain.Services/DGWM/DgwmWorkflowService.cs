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
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s for the <see cref="User"/>.
        /// </summary>
        /// <param name="openWorkflows">List of <see cref="DgwmWorkflow"/>s to check.</param>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.</returns>
        public List<DgwmWorkflowReviewLine> GetCurrentReviewerLines(List<DgwmWorkflow> openWorkflows, User user)
        {
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            foreach (var workflow in openWorkflows)
            {
                var currentReviewedLine = workflow.GetReviewingReviewLine();
                if (currentReviewedLine.Reviewer.Id == user.Id)
                {
                    reviewLines.Add(currentReviewedLine);
                }
            }

            return reviewLines;
        }

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.</returns>
        public List<DgwmWorkflowReviewLine> GetCurrentReviewerLines(User user)
        {
            var openWorkflows = GetOpenWorkflowsForUser(user);
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            foreach (var workflow in openWorkflows)
            {
                var currentReviewedLine = workflow.GetReviewingReviewLine();
                if (currentReviewedLine.Reviewer.Id == user.Id)
                {
                    reviewLines.Add(currentReviewedLine);
                }
            }

            return reviewLines;
        }

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed.</returns>
        public List<DgwmWorkflowReviewLine> GetReviewerLines(User user)
        {
            var openWorkflows = GetOpenWorkflowsForUser(user);
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            foreach (var workflow in openWorkflows)
            {
                foreach (var reviewLine in workflow.ReviewerLines)
                {
                    if (reviewLine.Reviewer.Id == user.Id)
                    {
                        reviewLines.Add(reviewLine);
                    }
                }
            }

            return reviewLines;
        }

        /// <summary>
        /// Method for getting all open <see cref="DgwmWorkflow"/>s for a given <see cref="User"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to get the <see cref="DgwmWorkflow"/>s for.</param>
        /// <returns>All open <see cref="DgwmWorkflow"/>s for a given <see cref="User"/>.</returns>
        private List<DgwmWorkflow> GetOpenWorkflowsForUser(User user)
        {
            var workflowsToReturn = new List<DgwmWorkflow>();
            var dgwmWorkflows = GetAll()
                .Where(workflow => workflow.State != DgwmWorkflowState.Closed)
                .ToList();

            foreach (var workFlow in dgwmWorkflows)
            {
                // We only care about the DgwmWorkflow object, but in order to check if the current user is included in a work-flow
                // we need to check each of the review lines.
                // Thus if any of the review lines contains the current user, return the DgwmWorkflow and break.
                foreach (var reviewLine in workFlow.ReviewerLines)
                {
                    if (reviewLine.Reviewer != null && reviewLine.Reviewer.Id == user.Id)
                    {
                        workflowsToReturn.Add(workFlow);
                        break;
                    }
                }
            }

            return workflowsToReturn;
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
