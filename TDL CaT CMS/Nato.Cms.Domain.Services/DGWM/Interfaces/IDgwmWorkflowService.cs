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
    }
}
