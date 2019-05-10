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
        public DgwmWorkflowService(
            UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Method for getting a <see cref="DgwmWorkflowReviewLine"/> by the Id.
        /// </summary>
        /// <param name="reviewLineId">The Id of the <see cref="DgwmWorkflowReviewLine"/>.</param>
        /// <returns>A <see cref="DgwmWorkflowReviewLine"/>.</returns>
        public DgwmWorkflowReviewLine GetReviewLine(int reviewLineId)
        {
            return UnitOfWork.GetRepository<DgwmWorkflowReviewLine>().Get(reviewLineId);
        }

        /// <summary>
        /// Method for updating all the global nhqc3s roles in all current workflows.
        /// </summary>
        public void UpdateGlobalNhqc3sRoles()
        {
            var workflows = GetAll()
                .Where(workflow => workflow.State != DgwmWorkflowState.Closed)
                .ToList();

            var globalNhqc3sRoleUsers = UnitOfWork.GetRepository<Nhqc3sGlobalRole>()
                .UnderlyingDbSet()
                .Where(role => role.Role != GlobalRole.iHubPublishing)
                .ToList();

            using (var transaction = Repository.BeginTransaction())
            {
                foreach (var workflow in workflows)
                {
                    var reviewLinesToUpdate = workflow.ReviewerLines;

                    UpdateReviewGlobalRoles(globalNhqc3sRoleUsers, reviewLinesToUpdate, DgwmReviewerType.DeputyDirector, GlobalRole.DeputyDirector);
                    UpdateReviewGlobalRoles(globalNhqc3sRoleUsers, reviewLinesToUpdate, DgwmReviewerType.NationalCoViceChairman, GlobalRole.NationalCoViceChairman);
                    UpdateReviewGlobalRoles(globalNhqc3sRoleUsers, reviewLinesToUpdate, DgwmReviewerType.Director, GlobalRole.Director);
                    UpdateReviewGlobalRoles(globalNhqc3sRoleUsers, reviewLinesToUpdate, DgwmReviewerType.Dgims, GlobalRole.Dgims);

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
        /// Method for getting all the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the <see cref="DgwmWorkflowReviewLine"/>(s) for.</param>
        /// <returns>All the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.</returns>
        public IEnumerable<DgwmWorkflowReviewLine> GetDgwmWorkflowReviewLinesForReviewer(User user)
        {
            var returnResult = new List<DgwmWorkflowReviewLine>();
            returnResult = UnitOfWork.GetRepository<DgwmWorkflowReviewLine>()
                .Get()
                .Where(reviewLine =>
                    reviewLine.Reviewer != null &&
                    reviewLine.Reviewer.Id == user.Id)
                .ToList();

            return returnResult;
        }

        /// <summary>
        /// Method for updating the global nhqc3s roles for workflows.
        /// </summary>
        /// <param name="nhqc3sglobalRoleUsers">The global role users.</param>
        /// <param name="reviewLinesToUpdate">The review lines to update.</param>
        /// <param name="reviewerType">The reviewer type.</param>
        /// <param name="globalRole">The global role.</param>
        private void UpdateReviewGlobalRoles(
            List<Nhqc3sGlobalRole> nhqc3sglobalRoleUsers,
            ICollection<DgwmWorkflowReviewLine> reviewLinesToUpdate,
            DgwmReviewerType reviewerType,
            GlobalRole globalRole)
        {
            var reviewLineForRole = reviewLinesToUpdate.SingleOrDefault(line => line.ReviewerType == reviewerType);

            // Reviewers can be removed from roles, so only update if the line has a reviewer assigned.
            if (reviewLineForRole?.Reviewer != null)
            {
                var user = UnitOfWork.GetRepository<User>().Get(nhqc3sglobalRoleUsers.Single(role => role.Role == globalRole).UserId.Value);
                reviewLineForRole.Reviewer = user;
            }
        }
    }
}
