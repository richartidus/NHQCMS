using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.CommentModal;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.CommentModal
{
    /// <summary>
    /// Tests for <see cref="CommentRecordActionViewModel"/>.
    /// </summary>
    [TestClass]
    public class CommentRecordActionViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="CommentRecordActionViewModel"/> correctly sets properties when
        /// provided with a <see cref="RecordAction"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var action = RecordActionModels.GetValidRecordAction(1);

            var viewModel = new CommentRecordActionViewModel(action);

            Assert.AreEqual(action.Id, viewModel.Id);
            Assert.AreEqual(action.Description, viewModel.Description);
            Assert.AreEqual(action.Comments, viewModel.Comments);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="CommentRecordActionViewModel"/> throws if provided a null
        /// <see cref="RecordAction"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new CommentRecordActionViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionToComment", exception.ParamName);
            }
        }
    }
}
