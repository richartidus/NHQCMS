using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="AgendaActionItemTests"/> domain model.
    /// </summary>
    [TestClass]
    public class AgendaActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();
            var expectedString =
                $"{actionItem.AgendaAgendaItem.AgendaSectionHeader.Agenda.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AgendaAgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void AgendaItem_Valid_Stores()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();
            var expectedAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();

            actionItem.AgendaAgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.AgendaAgendaItem);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AcceptingResponses"/> returns false if
        /// <see cref="BaseActionItem.Deadline"/> is in the past.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_DeadlinePassed_False()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            // Set the deadline to be 1 day in the past.
            actionItem.Deadline = DateTimeOffset.UtcNow.AddDays(-1);

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AcceptingResponses"/> returns false if
        /// <see cref="AgendaActionItem.Meeting"/> is closed.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_MeetingClosed_False()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            actionItem.Meeting.Status = MeetingStatus.Closed;

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AcceptingResponses"/> returns false if
        /// <see cref="AgendaActionItem.Meeting"/> has a <see cref="Report"/>.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_MeetingHasRecordOfMeeting_False()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            // Assign the meeting a report so it is in an invalid state.
            actionItem.Meeting.RecordOfMeeting = RecordModels.GetValidRecord();

            Assert.IsFalse(actionItem.AcceptingResponses);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AcceptingResponses"/> returns true if in a valid state to accept
        /// responses.
        /// </summary>
        [TestMethod]
        public void AcceptingResponses_Accepting_True()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            // Configure the item so that it is accepting responses.
            actionItem.Deadline = DateTimeOffset.UtcNow.AddDays(1);
            actionItem.Meeting.Status = MeetingStatus.Open;
            actionItem.Meeting.RecordOfMeeting = null;

            Assert.IsTrue(actionItem.AcceptingResponses);
        }
    }
}
