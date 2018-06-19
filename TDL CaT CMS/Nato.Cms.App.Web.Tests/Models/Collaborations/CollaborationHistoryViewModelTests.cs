using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="CollaborationHistoryViewModel"/>.
    /// </summary>
    [TestClass]
    public class CollaborationHistoryViewModelTests
    {
        /// <summary>
        /// Ensures that providing a null <see cref="DocumentCollaboration"/> list throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaboratorHistoryModalViewModel_GivenNullCollaborations_ThrowsArgumentNullException()
        {
            const string documentNumber = "Test Document #1";
            try
            {
                var viewModel = new CollaborationHistoryViewModel(null, documentNumber);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborations", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="CollaborationHistoryViewModel.DocumentNumber"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaboratorHistoryModalViewModel_GivenNullDocumentNumber_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new CollaborationHistoryViewModel(new Mock<IEnumerable<CollaborationHistoryItemViewModel>>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentNumber", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a valid document number value will set the <see cref="CollaborationHistoryViewModel.DocumentNumber"/> in the model.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryViewModel_GivenValidDocumentNumber_SetsDocumentNumber()
        {
            const string documentNumber = "Test Document #1";
            var viewModel = new CollaborationHistoryViewModel(new Mock<IEnumerable<CollaborationHistoryItemViewModel>>().Object, documentNumber);
            Assert.AreEqual(documentNumber, viewModel.DocumentNumber);
        }

        /// <summary>
        /// Ensures that providing a valid <see cref="DocumentCollaboration"/> list will set the
        /// <see cref="CollaborationHistoryViewModel.Collaborations"/> in the model.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryViewModel_GivenValidCollaborations_SetsCollaboration()
        {
            const string documentNumber = "Test Document #1";
            var collaborations = new Mock<IEnumerable<CollaborationHistoryItemViewModel>>().Object;
            var viewModel = new CollaborationHistoryViewModel(collaborations, documentNumber);
            Assert.AreEqual(collaborations, viewModel.Collaborations);
        }
    }
}
