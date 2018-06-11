using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="AcknowledgeCollaborationViewModel"/> class.
    /// </summary>
    [TestClass]
    public class AcknowledgeCollaborationViewModelTests
    {
        /// <summary>
        /// Given a null <see cref="DocumentCollaboration"/>, throw a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaborationViewModel_GivenNullDocumentCollaboration_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new AcknowledgeCollaborationViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("collaboration", exception.ParamName);
            }
        }

        /// <summary>
        /// Given a valid <see cref="DocumentCollaboration"/>, ensure that the <see cref="AcknowledgeCollaborationViewModel.ExpiryDate"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaborationViewModel_GivenDocumentCollaboration_SetsExpiryDate()
        {
            var expiryDate = DateTime.UtcNow.AddDays(5);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(expiryDate);

            var viewModel = new AcknowledgeCollaborationViewModel(documentCollaboration);

            Assert.AreEqual(expiryDate.ToEndOfDay(), viewModel.ExpiryDate);
        }

        /// <summary>
        /// Given a valid <see cref="DocumentCollaboration"/>, ensure that the <see cref="AcknowledgeCollaborationViewModel.CollaborationId"/>
        /// property is set.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaborationViewModel_GivenDocumentCollaboration_SetsCollaborationId()
        {
            const int collaborationId = 5;
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, collaborationId);

            var viewModel = new AcknowledgeCollaborationViewModel(documentCollaboration);

            Assert.AreEqual(collaborationId, viewModel.CollaborationId);
        }
    }
}
