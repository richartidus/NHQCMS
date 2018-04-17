using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="CollaborationSummaryViewModel"/> model.
    /// </summary>
    [TestClass]
    public class CollaborationSummaryViewModelTests
    {
        /// <summary>
        /// Ensures that providing a null <see cref="DocumentCollaboration"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaborationSummaryViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new CollaborationSummaryViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that provided a <see cref="DocumentCollaboration"/>, the <see cref="CollaborationSummaryViewModel.Messages"/>
        /// property is set and ordered correctly, by the <see cref="CollaborationMessage.TimeSubmitted"/> field.
        /// </summary>
        [TestMethod]
        public void CollaborationSummaryViewModel_GivenCollaboration_SetsMessagesOrdered()
        {
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow);

            // Messsages are ordered by the time submitted.
            var orderedMessages = collaboration.CollaborationMessages.OrderByDescending(message => message.TimeSubmitted);

            var viewModel = new CollaborationSummaryViewModel(collaboration);

            CollectionAssert.AreEqual(orderedMessages.ToList(), viewModel.Messages.ToList());
        }

        /// <summary>
        /// Ensures that providing a <see cref="DocumentCollaboration"/> sets the <see cref="CollaborationSummaryViewModel.CollaborationId"/>
        /// property.
        /// </summary>
        [TestMethod]
        public void CollaborationSummaryViewModel_GivenCollaboration_SetsId()
        {
            const int id = 1;
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow, id);

            var viewModel = new CollaborationSummaryViewModel(collaboration);

            Assert.AreEqual(id, viewModel.CollaborationId);
        }
    }
}
