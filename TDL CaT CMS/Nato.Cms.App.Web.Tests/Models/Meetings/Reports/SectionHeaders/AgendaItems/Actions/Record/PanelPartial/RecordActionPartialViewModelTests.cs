using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="RecordActionPartialViewModel"/>.
    /// </summary>
    [TestClass]
    public class RecordActionPartialViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialViewModel"/> throws if a null
        /// <see cref="RecordAgendaItem"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullRecordAgendaItem_Throws()
        {
            try
            {
                new RecordActionPartialViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("recordAgendaItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionPartialViewModel.RecordAgendaItemId"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsRecordAgendaItemId()
        {
            const int expectedId = 99999;
            var validRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem(expectedId);

            var viewModel = new RecordActionPartialViewModel(validRecordAgendaItem);

            Assert.AreEqual(expectedId, viewModel.RecordAgendaItemId);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionPartialViewModel.RecordActions"/> property to an empty list if there are no actions.
        /// </summary>
        [TestMethod]
        public void Constructor_NoRecordActions_SetsEmptyList()
        {
            // Get a record agenda item and ensure it has no actions for the test.
            var validRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            validRecordAgendaItem.RecordActions = new List<RecordAction>();

            // Build the view model.
            var viewModel = new RecordActionPartialViewModel(validRecordAgendaItem);

            // Assert the view model property has been set to an empty list (and is not null).
            Assert.IsNotNull(viewModel.RecordActions);
            Assert.IsFalse(viewModel.RecordActions.Any());
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialViewModel"/> correctly sets the
        /// <see cref="RecordActionPartialViewModel.RecordActions"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_WithRecordActions_SetsRecordActions()
        {
            const int expectedRecordActionId = 99999;

            var recordAgendaItemWithActions = RecordAgendaItemModels.GetValidRecordAgendaItem();
            recordAgendaItemWithActions.RecordActions = new List<RecordAction>
            {
                RecordActionModels.GetValidRecordAction(expectedRecordActionId)
            };

            var viewModel = new RecordActionPartialViewModel(recordAgendaItemWithActions);

            Assert.IsTrue(viewModel.RecordActions.Any(recordActionPartialItemViewModel =>
                recordActionPartialItemViewModel.Id == expectedRecordActionId));
        }

        /// <summary>
        /// Ensures the constructor of <see cref="RecordActionPartialViewModel"/> correctly orders the
        /// <see cref="RecordActionPartialViewModel.RecordActions"/> property by position.
        /// </summary>
        [TestMethod]
        public void Constructor_WithRecordActions_OrdersRecordActions()
        {
            // Creates actions which not ordered by position.
            var actionA = RecordActionModels.GetValidRecordAction(1);
            actionA.Position = 2;
            var actionB = RecordActionModels.GetValidRecordAction(2);
            actionB.Position = 1;

            // Add the actions to the item, ensuring the order is still wrong.
            var recordAgendaItemWithActions = RecordAgendaItemModels.GetValidRecordAgendaItem();
            recordAgendaItemWithActions.RecordActions = new List<RecordAction> { actionA, actionB };

            // Create the view model.
            var viewModel = new RecordActionPartialViewModel(recordAgendaItemWithActions);

            // Ensure they are now organised by position.
            Assert.IsTrue(viewModel.RecordActions.First().Position == 1);
            Assert.IsTrue(viewModel.RecordActions.Last().Position == 2);
        }
    }
}
