using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.DGWM.Interfaces
{
    /// <summary>
    /// Interface service for interaction with <see cref="DgwmWorkflow"/> entities.
    /// </summary>
    public interface IDgwmWorkflowService : IBaseDbEntityService<DgwmWorkflow>
    {
        /// <summary>
        /// Method for getting a <see cref="DgwmWorkflowReviewLine"/> by the Id.
        /// </summary>
        /// <param name="reviewLineId">The Id of the <see cref="DgwmWorkflowReviewLine"/>.</param>
        /// <returns>A <see cref="DgwmWorkflowReviewLine"/>.</returns>
        DgwmWorkflowReviewLine GetReviewLine(int reviewLineId);

        /// <summary>
        /// Method for updating all the global nhqc3s roles in all current workflows.
        /// </summary>
        void UpdateGlobalNhqc3sRoles();

        /// <summary>
        /// Method for removing a <see cref="DgwmWorkflowReviewLine"/> from a <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="reviewLineToRemove">The <see cref="DgwmWorkflowReviewLine"/> to remove.</param>
        void RemoveReviewLineFromWorkflow(DgwmWorkflowReviewLine reviewLineToRemove);

        /// <summary>
        /// Method for removing all given <see cref="DgwmWorkflowReviewLine"/>(s) from the <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="reviewLinesToRemove">The <see cref="DgwmWorkflowReviewLine"/>(s) to remove.</param>
        void RemoveAllReviewLinesFromWorkflow(IEnumerable<DgwmWorkflowReviewLine> reviewLinesToRemove);

        /// <summary>
        /// Method for cancelling a <see cref="DgwmWorkflow"/> entity.
        /// </summary>
        /// <param name="workflow"><see cref="DgwmWorkflow"/> to cancel.</param>
        void CancelReview(DgwmWorkflow workflow);

        /// <summary>
        /// Method for getting all the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the <see cref="DgwmWorkflowReviewLine"/>(s) for.</param>
        /// <returns>All the <see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.</returns>
        IEnumerable<DgwmWorkflowReviewLine> GetDgwmWorkflowReviewLinesForReviewer(User user);
    }
}
