using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="RecordActionItemPartialItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class RecordActionItemPartialItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> throws if a null
        /// <see cref="RecordActionItem"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullReportAgendaItem_Throws()
        {
            try
            {
                new RecordActionItemPartialItemViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("recordActionItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.Id"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsId()
        {
            const int expectedId = 99999;
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem(expectedId);

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedId, viewModel.Id);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.FormattedNumber"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsFormattedNumber()
        {
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedFormattedNumber = validRecordActionItem.FormattedNumber;

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedFormattedNumber, viewModel.FormattedNumber);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.Description"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsAction()
        {
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedDescription = validRecordActionItem.Description;

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedDescription, viewModel.Description);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.Deadline"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsDeadline()
        {
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedDeadline = validRecordActionItem.Deadline;

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedDeadline, viewModel.Deadline);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.SilentProcedure"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsSilentProcedure()
        {
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedSilentProcedure = validRecordActionItem.SilentProcedure;

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedSilentProcedure, viewModel.SilentProcedure);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialItemViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialItemViewModel.Status"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordActionItem_SetsStatus()
        {
            var validRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedStatus = validRecordActionItem.Status;

            var viewModel = new RecordActionItemPartialItemViewModel(validRecordActionItem);

            Assert.AreEqual(expectedStatus, viewModel.Status);
        }
    }
}
