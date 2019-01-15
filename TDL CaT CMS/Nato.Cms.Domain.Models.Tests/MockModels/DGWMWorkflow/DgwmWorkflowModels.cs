using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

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

        /// <summary>
        /// Gets a valid <see cref="DgwmWorkflowReviewLine"/> for use in tests.
        /// </summary>
        /// <param name="id">Optional Id to set on the <see cref="DgwmWorkflowReviewLine"/>.</param>
        /// <returns>A valid <see cref="DgwmWorkflowReviewLine"/> for use in tests.</returns>
        public static DgwmWorkflowReviewLine GetValidDgwmWorkflowReviewLine(int id = 1)
        {
            return new DgwmWorkflowReviewLine(id)
            {
                Workflow = GetValidDgwmWorkflow(DocumentModels.GetValidImsmDocument()),
                Reviewer = UserModels.GetValidUserWithAccount(1),
                ReviewerType = DgwmReviewerType.Contributor,
                ReviewLineState = DgwmWorkflowReviewLineState.Reviewing,
                Order = 2
            };
        }
    }
}
