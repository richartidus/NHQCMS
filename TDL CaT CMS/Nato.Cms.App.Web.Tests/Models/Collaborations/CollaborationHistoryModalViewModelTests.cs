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
        /// Ensures that providing null <see cref="Collaborations"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaboratorHistoryModalViewModel_GivenNullCollaborations_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new CollaborationHistoryModalViewModel(null, "Test Document #1");
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborations", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="DocumentNumber"/> throws a <see cref="ArgumentNullException"/>.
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
    }
}
