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
        /// Method for updating all the global cms roles in all current workflows.
        /// </summary>
        void UpdateGlobalCmsRoles();

        /// <summary>
        /// Method for cancelling a <see cref="DgwmWorkflow"/> entity.
        /// </summary>
        /// <param name="workflow"><see cref="DgwmWorkflow"/> to cancel.</param>
        void CancelReview(DgwmWorkflow workflow);

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.</returns>
        List<DgwmWorkflowReviewLine> GetCurrentReviewerLines(User user);

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed.</returns>
        List<DgwmWorkflowReviewLine> GetReviewerLines(User user);
    }
}
