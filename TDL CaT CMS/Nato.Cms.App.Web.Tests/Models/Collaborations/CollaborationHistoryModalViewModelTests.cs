using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="CollaborationHistoryModalViewModel"/>.
    /// </summary>
    [TestClass]
    public class CollaborationHistoryModalViewModelTests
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
                var viewModel = new CollaborationHistoryModalViewModel(null, documentNumber);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborations", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="CollaborationHistoryModalViewModel.DocumentNumber"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaboratorHistoryModalViewModel_GivenNullDocumentNumber_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new CollaborationHistoryModalViewModel(new Mock<IEnumerable<DocumentCollaboration>>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentNumber", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a valid document number value will set the <see cref="CollaborationHistoryModalViewModel.DocumentNumber"/> in the model.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryModalViewModel_GivenValidDocumentNumber_SetsDocumentNumber()
        {
            const string documentNumber = "Test Document #1";
            var viewModel = new CollaborationHistoryModalViewModel(new Mock<IEnumerable<DocumentCollaboration>>().Object, documentNumber);
            Assert.AreEqual(documentNumber, viewModel.DocumentNumber);
        }

        /// <summary>
        /// Ensures that providing a valid <see cref="DocumentCollaboration"/> list will set the
        /// <see cref="CollaborationHistoryModalViewModel.Collaborations"/> in the model.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryModalViewModel_GivenValidCollaborations_SetsCollaboration()
        {
            const string documentNumber = "Test Document #1";
            var collaborations = new Mock<IEnumerable<DocumentCollaboration>>().Object;
            var viewModel = new CollaborationHistoryModalViewModel(collaborations, documentNumber);
            Assert.AreEqual(collaborations, viewModel.Collaborations);
        }
    }
}
