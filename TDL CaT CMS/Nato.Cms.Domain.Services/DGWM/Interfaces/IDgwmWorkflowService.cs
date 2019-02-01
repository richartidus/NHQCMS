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
        /// Method for updating all the global nhqc3s roles in all current workflows.
        /// </summary>
        void UpdateGlobalNhqc3sRoles();

        /// <summary>
        /// Method for cancelling a <see cref="DgwmWorkflow"/> entity.
        /// </summary>
        /// <param name="workflow"><see cref="DgwmWorkflow"/> to cancel.</param>
        void CancelReview(DgwmWorkflow workflow);
    }
}
