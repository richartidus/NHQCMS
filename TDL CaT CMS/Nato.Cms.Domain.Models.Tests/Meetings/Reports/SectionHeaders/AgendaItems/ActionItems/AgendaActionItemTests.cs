using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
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
                $"{actionItem.AgendaItem.Section_Header.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void AgendaItem_Valid_Stores()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();
            var expectedAgendaItem = AgendaItemModels.GetValidAgendaItem();

            actionItem.AgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.AgendaItem);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IsInitialRaising"/> returns true if the item is the initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_Initial_True()
        {
            // Gets the action item to run the test on.
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            // Set the meeting raised at to be the same as the meeting the item belongs to.
            actionItem.MeetingRaisedAt = actionItem.Meeting;

            // Make sure this is the initial meeting.
            Assert.IsTrue(actionItem.IsInitialRaising);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IsInitialRaising"/> returns false if the item is not the initial
        /// raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_NotInitial_False()
        {
            // Gets the action item to run the test on.
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();

            // Set the meeting raised at to be a different meeting to the meeting the item belongs to.
            actionItem.MeetingRaisedAt = MeetingModels.GetValidMeeting(99999);

            // Make sure this is the initial meeting.
            Assert.IsFalse(actionItem.IsInitialRaising);
        }
    }
}
