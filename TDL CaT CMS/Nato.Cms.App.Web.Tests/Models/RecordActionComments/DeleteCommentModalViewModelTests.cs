using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.RecordActionComments;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.RecordActionComments
{
    /// <summary>
    /// Unit tests for <see cref="DeleteCommentModalViewModel"/>.
    /// </summary>
    [TestClass]
    public class DeleteCommentModalViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="DeleteCommentModalViewModel"/> throws if a null
        /// <see cref="RecordActionComment"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new DeleteCommentModalViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("comment", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DeleteCommentModalViewModel"/> throws if a non-editable comment is
        /// provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NonEditable_Throws()
        {
            // Make a comment non-editable by assigned a RecordActionItem to it.
            var nonEditableComment = RecordActionCommentModels.GetValidRecordActionComment();
            nonEditableComment.RecordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            try
            {
                new DeleteCommentModalViewModel(nonEditableComment);
                Assert.Fail($"{nameof(NonEditableCommentException)} not thrown.");
            }
            catch (NonEditableCommentException exception)
            {
                Assert.AreEqual(nonEditableComment, exception.NonEditableComment);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DeleteCommentModalViewModel"/> sets
        /// <see cref="DeleteCommentModalViewModel.Id"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsId()
        {
            var comment = RecordActionCommentModels.GetValidRecordActionComment();

            var viewModel = new DeleteCommentModalViewModel(comment);

            Assert.AreEqual(comment.Id, viewModel.Id);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DeleteCommentModalViewModel"/> sets
        /// <see cref="DeleteCommentModalViewModel.Comment"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsComment()
        {
            var comment = RecordActionCommentModels.GetValidRecordActionComment();

            var viewModel = new DeleteCommentModalViewModel(comment);

            Assert.AreEqual(comment.Comment, viewModel.Comment);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DeleteCommentModalViewModel"/> sets
        /// <see cref="DeleteCommentModalViewModel.ActionId"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsActionId()
        {
            var comment = RecordActionCommentModels.GetValidRecordActionComment();

            var viewModel = new DeleteCommentModalViewModel(comment);

            Assert.AreEqual(comment.RecordAction.Id, viewModel.ActionId);
        }
    }
}
