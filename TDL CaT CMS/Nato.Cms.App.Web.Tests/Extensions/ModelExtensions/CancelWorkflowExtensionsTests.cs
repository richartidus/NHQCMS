using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions.ModelExtensions;
using Nato.Cms.App.Web.Models.DocumentReview;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Extensions.ModelExtensions
{
    /// <summary>
    /// Tests for the <see cref="DgwmWorkflowExtensions"/> class.
    /// </summary>
    [TestClass]
    public class CancelWorkflowExtensionsTests
    {
        /// <summary>
        /// Ensure that creating a <see cref="CancelWorkflowViewModel"/> sets the <see cref="CancelWorkflowViewModel.DocumentId"/>
        /// correctly.
        /// </summary>
        [TestMethod]
        public void ToCancelViewModel_GivenWorkflow_SetsDocumentId()
        {
            const int documentId = 999;
            var document = DocumentModels.GetValidAc322DocumentModel(documentId);
            var workflow = DgwmWorkflowModels.GetValidDgwmWorkflow(document);

            var viewModel = workflow.ToCancelViewModel();

            Assert.AreEqual(documentId, viewModel.DocumentId);
        }

        /// <summary>
        /// Ensure that creating a <see cref="CancelWorkflowViewModel"/> sets the <see cref="CancelWorkflowViewModel.WorkflowId"/>
        /// correctly.
        /// </summary>
        [TestMethod]
        public void ToCancelViewModel_GivenWorkflow_SetsWorkflowId()
        {
            var workflow = DgwmWorkflowModels.GetValidDgwmWorkflow();

            var viewModel = workflow.ToCancelViewModel();

            Assert.AreEqual(workflow.Id, viewModel.WorkflowId);
        }
    }
}
