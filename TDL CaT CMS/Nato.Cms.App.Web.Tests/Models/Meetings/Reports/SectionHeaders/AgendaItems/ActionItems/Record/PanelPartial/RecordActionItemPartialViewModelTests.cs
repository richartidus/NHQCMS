using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="RecordActionItemPartialViewModel"/>.
    /// </summary>
    [TestClass]
    public class RecordActionItemPartialViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialViewModel"/> throws if a null
        /// <see cref="RecordAgendaItem"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullRecordAgendaItem_Throws()
        {
            try
            {
                new RecordActionItemPartialViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("recordAgendaItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialViewModel.RecordAgendaItemId"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_ValidRecordAgendaItem_SetsId()
        {
            const int expectedId = 99999;
            var validRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem(expectedId);

            var viewModel = new RecordActionItemPartialViewModel(validRecordAgendaItem);

            Assert.AreEqual(expectedId, viewModel.RecordAgendaItemId);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialViewModel.RecordActionItems"/> property to an empty list if there are no
        /// action items.
        /// </summary>
        [TestMethod]
        public void Constructor_NoRecordActionItems_SetsEmptyList()
        {
            // Get a report agenda item and ensure it has no record actions for the test.
            var validRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            validRecordAgendaItem.RecordActionItems = new List<RecordActionItem>();

            // Build the view model.
            var viewModel = new RecordActionItemPartialViewModel(validRecordAgendaItem);

            // Assert the view model property has been set to an empty list (and is not null).
            Assert.IsNotNull(viewModel.RecordActionItems);
            Assert.IsFalse(viewModel.RecordActionItems.Any());
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionItemPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionItemPartialViewModel.RecordActionItems"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_WithRecordActionItems_SetsRecordActionItems()
        {
            const int expectedRecordActionItemId = 99999;

            var recordAgendaItemWithActionItems = RecordAgendaItemModels.GetValidRecordAgendaItem();
            recordAgendaItemWithActionItems.RecordActionItems = new List<RecordActionItem>
            {
                RecordActionItemModels.GetValidRecordActionItem(expectedRecordActionItemId)
            };

            var viewModel = new RecordActionItemPartialViewModel(recordAgendaItemWithActionItems);

            Assert.IsTrue(viewModel.RecordActionItems.Any(recordActionItemPartialItemViewModel =>
                recordActionItemPartialItemViewModel.Id == expectedRecordActionItemId));
        }
    }
}
