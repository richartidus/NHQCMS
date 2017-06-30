using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="DgwmWorkflow"/> models for use in tests.
    /// </summary>
    public static class DgwmWorkflowModels
    {
        /// <summary>
        /// Gets a valid <see cref="DgwmWorkflow"/> for use in tests.
        /// </summary>
        /// <returns>New valid model.</returns>
        public static DgwmWorkflow GetValidDgwmWorkflow()
        {
            return new DgwmWorkflow(
                DocumentModels.GetValidAc322DocumentModel(),
                UserModels.GetValidUser());
        }
    }
}
