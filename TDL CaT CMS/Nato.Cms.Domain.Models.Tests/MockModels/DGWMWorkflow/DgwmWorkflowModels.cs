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
            return GetValidDgwmWorkflow(DocumentModels.GetValidAc322DocumentModel());
        }

        /// <summary>
        /// Gets a valid <see cref="DgwmWorkflow"/> for use in tests.
        /// </summary>
        /// <param name="document">The document to retrieve the workflow for.</param>
        /// <returns>New valid model.</returns>
        public static DgwmWorkflow GetValidDgwmWorkflow(ImsDocument document)
        {
            return new DgwmWorkflow(
                document,
                UserModels.GetValidUser());
        }
    }
}
