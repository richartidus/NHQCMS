using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.RecordActionComments.ManageModal;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.RecordActionComments.ManageModal
{
    /// <summary>
    /// Unit tests for <see cref="ManageModalViewModel"/>.
    /// </summary>
    [TestClass]
    public class ManageModalViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="ManageModalViewModel"/> throws if a null
        /// <see cref="RecordAction"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new ManageModalViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("recordAction", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="ManageModalViewModel"/> correctly sets
        /// <see cref="ManageModalViewModel.ActionId"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsActionId()
        {
            var recordAction = RecordActionModels.GetValidRecordAction();

            var viewModel = new ManageModalViewModel(recordAction);

            Assert.AreEqual(recordAction.Id, viewModel.ActionId);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="ManageModalViewModel"/> correctly sets
        /// <see cref="ManageModalViewModel.ActionDescription"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsActionDescription()
        {
            var recordAction = RecordActionModels.GetValidRecordAction();

            var viewModel = new ManageModalViewModel(recordAction);

            Assert.AreEqual(recordAction.Description, viewModel.ActionDescription);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="ManageModalViewModel"/> correctly sets
        /// <see cref="ManageModalViewModel.Comments"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsComments()
        {
            var recordAction = RecordActionModels.GetValidRecordAction();
            var expectedCollection = recordAction.Comments.Select(comment => new CommentViewModel(comment));

            var viewModel = new ManageModalViewModel(recordAction);

            CollectionAssert.AreEquivalent(
                expectedCollection.Select(comment => comment.Id).ToList(),
                viewModel.Comments.Select(comment => comment.Id).ToList());
        }
    }
}
