using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="RecordActionPartialItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class RecordActionPartialItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialItemViewModel"/> sets the
        /// <see cref="RecordActionPartialItemViewModel.State"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsState()
        {
            const AgendaItemElementState expectedState = AgendaItemElementState.Closed;
            var recordAction = RecordActionModels.GetValidRecordAction();
            recordAction.State = expectedState;

            var viewModel = new RecordActionPartialItemViewModel(recordAction);

            Assert.AreEqual(expectedState, viewModel.State);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialItemViewModel"/> sets the
        /// <see cref="RecordActionPartialItemViewModel.Status"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsStatus()
        {
            const DiscussionStatus expectedStatus = DiscussionStatus.ToBeRevisited;
            var recordAction = RecordActionModels.GetValidRecordAction();
            recordAction.Status = expectedStatus;

            var viewModel = new RecordActionPartialItemViewModel(recordAction);

            Assert.AreEqual(expectedStatus, viewModel.Status);
        }
    }
}
