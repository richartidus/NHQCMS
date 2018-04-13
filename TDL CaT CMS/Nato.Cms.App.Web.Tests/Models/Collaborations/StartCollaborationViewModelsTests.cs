using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="StartCollaborationViewModel"/>.
    /// </summary>
    [TestClass]
    public class StartCollaborationViewModelsTests
    {
        /// <summary>
        /// Ensures that providing a document id sets the <see cref="StartCollaborationViewModel.DocumentId"/> property.
        /// </summary>
        [TestMethod]
        public void StartCollaborationViewModel_GivenDocumentId_SetsDocumentId()
        {
            const int documentId = 5;

            var viewModel = new StartCollaborationViewModel(documentId);

            Assert.AreEqual(documentId, viewModel.DocumentId);
        }

        /// <summary>
        /// Ensures that providing a document id sets the <see cref="StartCollaborationViewModel.Collaborators"/>.
        /// </summary>
        [TestMethod]
        public void StartCollaborationViewModel_GivenDocumentId_SetsCollaboratorsDocumentId()
        {
            const int documentId = 5;

            var viewModel = new StartCollaborationViewModel(documentId);

            Assert.IsNotNull(viewModel.Collaborators);
            Assert.AreEqual(documentId, viewModel.Collaborators.DocumentId);
        }
    }
}
