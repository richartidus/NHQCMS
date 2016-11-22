using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="RecordActionItemTests"/> domain model.
    /// </summary>
    [TestClass]
    public class RecordActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedString =
                $"{actionItem.RecordAgendaItem.RecordSectionHeader.Record.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.RecordAgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void RecordAgendaItem_Valid_Stores()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();

            actionItem.RecordAgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.RecordAgendaItem);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.State"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void State_Valid_Stores()
        {
            const AgendaItemElementState expectedState = AgendaItemElementState.Closed;
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            recordActionItem.State = expectedState;

            Assert.AreEqual(expectedState, recordActionItem.State);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.State"/> defaults to <see cref="AgendaItemElementState.Open"/> for
        /// a new item.
        /// </summary>
        [TestMethod]
        public void State_NewActionItem_NotDiscussed()
        {
            var actionItem = new RecordActionItem();

            Assert.AreEqual(AgendaItemElementState.Open, actionItem.State);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns true if the action item is in a state where
        /// it can accept responses.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_AcceptingState_True()
        {
            // Get a mock action item to test against.
            var actionItemMock = RecordActionItemModels.GetValidRecordActionItem();

            // Ensure the action item is in a state where it can accept responses (open, before deadline and
            // has open meeting).
            actionItemMock.Deadline = DateTimeOffset.UtcNow.AddDays(1);

            // Assert returns correct value.
            Assert.IsTrue(actionItemMock.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns false if
        /// <see cref="RecordActionItem.State"/> is <see cref="AgendaItemElementState.Closed"/>.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_Closed_False()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            actionItem.State = AgendaItemElementState.Closed;

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItem.AcceptingResponses"/> returns false if the
        /// <see cref="BaseActionItem.Deadline"/> has passed.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_PastDeadline_False()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Set deadline in the past.
            actionItem.Deadline = DateTimeOffset.UtcNow.AddHours(-1);

            Assert.IsFalse(actionItem.AcceptingResponses);
        }
    }
}
