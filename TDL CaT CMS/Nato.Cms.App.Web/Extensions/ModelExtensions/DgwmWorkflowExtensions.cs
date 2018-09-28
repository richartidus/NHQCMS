using Nato.Cms.App.Web.Models.DocumentReview;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.App.Web.Extensions.ModelExtensions
{
    /// <summary>
    /// Extension methods for the <see cref="DgwmWorkflow"/> entity.
    /// </summary>
    public static class DgwmWorkflowExtensions
    {
        /// <summary>
        /// Convert a <see cref="DgwmWorkflow"/> to a <see cref="CancelWorkflowViewModel"/>.
        /// </summary>
        /// <param name="dgwmWorkflow">The <see cref="DgwmWorkflow"/> to convert to a <see cref="CancelWorkflowViewModel"/>.</param>
        /// <returns>Cancel view model, constructed from a <see cref="DgwmWorkflow"/>.</returns>
        public static CancelWorkflowViewModel ToCancelViewModel(this DgwmWorkflow dgwmWorkflow)
        {
            return new CancelWorkflowViewModel
            {
                DocumentId = dgwmWorkflow.Document.Id,
                WorkflowId = dgwmWorkflow.Id
            };
        }
    }
}