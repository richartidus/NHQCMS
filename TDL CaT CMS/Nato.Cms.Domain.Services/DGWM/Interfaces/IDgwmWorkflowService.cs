using System.Collections.Generic;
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
        /// Method for updating all the global cms roles in all current workflows.
        /// </summary>
        void UpdateGlobalCmsRoles();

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
    }
}
