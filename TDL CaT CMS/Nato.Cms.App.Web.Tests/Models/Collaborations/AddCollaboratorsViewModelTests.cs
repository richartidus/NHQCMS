using System;
using Microsoft.SharePoint.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="AddCollaboratorsViewModel"/> view model.
    /// </summary>
    [TestClass]
    public class AddCollaboratorsViewModelTests
    {
        /// <summary>
        /// Ensure that providing a null <see cref="DocumentCollaboration"/> entity throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaboratorsViewModel_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new AddCollaboratorsViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that providing a <see cref="DocumentCollaboration"/> sets the <see cref="AddCollaboratorsViewModel.CollaborationId"/>
        /// property correctly.
        /// </summary>
        [TestMethod]
        public void AddCollaboratorsViewModel_GivenCollaboration_SetsCollaborationId()
        {
            const int collaborationId = 5;
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, collaborationId);

            var viewModel = new AddCollaboratorsViewModel(documentCollaboration);

            Assert.AreEqual(collaborationId, viewModel.CollaborationId);
        }

        /// <summary>
        /// Ensure that providing a <see cref="DocumentCollaboration"/> sets the <see cref="AddCollaboratorsViewModel.Collaborators"/>
        /// property correctly.
        /// </summary>
        [TestMethod]
        public void AddCollaboratorsViewModel_GivenCollaboration_SetsCollaboratorsDocumentId()
        {
            const int documentId = 5;
            var mockDocument = DocumentModels.GetValidChangeProposal(documentId);
            var mockRevision = RevisionModels.GetValidRevisionWithDocument(mockDocument);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, mockRevision.Object);

            var viewModel = new AddCollaboratorsViewModel(documentCollaboration);

            Assert.IsNotNull(viewModel.Collaborators);
            Assert.AreEqual(documentId, viewModel.Collaborators.DocumentId);
        }

        /// <summary>
        /// Ensure that an exception is thrown when given a null <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaboratorsViewModel_GivenNullUser_ThrowNullExceptionError()
        {

        }
    }
}
