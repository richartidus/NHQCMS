using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="CollaborationHistoryItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class CollaborationHistoryItemViewModelTests
    {
        /// <summary>
        /// Ensures a <see cref="ArgumentNullException"/> is thrown when provided a null parameter.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryItemViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new CollaborationHistoryItemViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the <see cref="CollaborationHistoryItemViewModel.CollaborationId"/> property is
        /// set when a valid <see cref="DocumentCollaboration"/> is provided.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryItemViewModel_GivenCollaboration_SetsId()
        {
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddYears(1));

            var viewModel = new CollaborationHistoryItemViewModel(collaboration);

            Assert.AreEqual(collaboration.Id, viewModel.CollaborationId);
        }

        /// <summary>
        /// Ensures that the <see cref="CollaborationHistoryItemViewModel.StartDate"/> property is
        /// set when a valid <see cref="DocumentCollaboration"/> is provided.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryItemViewModel_GivenCollaboration_SetsStartDate()
        {
            var endDate = DateTime.UtcNow.AddYears(1);
            var collaboration = DocumentCollaborationModels.GetCollaboration(endDate);

            var viewModel = new CollaborationHistoryItemViewModel(collaboration);

            Assert.AreEqual(collaboration.StartDate, viewModel.StartDate);
        }

        /// <summary>
        /// Ensures that the <see cref="CollaborationHistoryItemViewModel.EndDate"/> property is
        /// set when a valid <see cref="DocumentCollaboration"/> is provided.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryItemViewModel_GivenCollaboration_SetsEndDate()
        {
            var startDate = DateTime.UtcNow.AddYears(1);
            var endDate = startDate.AddDays(30);

            var collaboration = DocumentCollaborationModels.GetCollaboration(startDate);
            collaboration.EndDate = endDate;

            var viewModel = new CollaborationHistoryItemViewModel(collaboration);

            Assert.AreEqual(endDate, viewModel.EndDate);
        }

        /// <summary>
        /// Ensures that the <see cref="CollaborationHistoryItemViewModel.DisplayName"/> property is
        /// set when a valid <see cref="DocumentCollaboration"/> is provided.
        /// </summary>
        [TestMethod]
        public void CollaborationHistoryItemViewModel_GivenCollaboration_SetsDisplayName()
        {
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddYears(1));

            var viewModel = new CollaborationHistoryItemViewModel(collaboration);

            Assert.AreEqual(collaboration.OriginatorUser.DisplayName, viewModel.DisplayName);
        }
    }
}
