using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models.DocumentReview
{
    /// <summary>
    /// The view model for cancelling a <see cref="DgwmWorkflow"/>.
    /// </summary>
    public class CancelWorkflowViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="DgwmWorkflow"/> that is being cancelled.
        /// </summary>
        public int WorkflowId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/> that the workflow is for.
        /// </summary>
        public int DocumentId { get; set; }
    }
}