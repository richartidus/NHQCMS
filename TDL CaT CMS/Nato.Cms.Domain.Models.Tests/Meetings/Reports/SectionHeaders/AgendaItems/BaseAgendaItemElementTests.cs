using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Tests for <see cref="BaseAgendaItemElement{T}"/>.
    /// </summary>
    [TestClass]
    public class BaseAgendaItemElementTests
    {
        /// <summary>
        /// Ensures that <see cref="BaseAgendaItemElement{T}.GetMeetingRaisedAt"/> returns the current meeting if the
        /// element is not carried over.
        /// </summary>
        [TestMethod]
        public void GetMeetingRaisedAt_NotCarriedOver_ReturnsCurrentMeeting()
        {
            var baseElement = GetDerivedBaseAgendaItemElement();
            var expectedMeeting = baseElement.Meeting;

            Assert.AreEqual(expectedMeeting, baseElement.GetMeetingRaisedAt());
        }

        /// <summary>
        /// Ensures that <see cref="BaseAgendaItemElement{T}.IsInitialRaising"/> returns true if the element is the
        /// initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_Initial_True()
        {
            // Gets the element to run the test on.
            var baseElement = GetDerivedBaseAgendaItemElement();

            // Removes any previous item that the test item was carried over from, causing this to be the initial
            // raising.
            baseElement.CarriedOverFrom = null;

            // Make sure this is the initial meeting.
            Assert.IsTrue(baseElement.IsInitialRaising);
        }

        /// <summary>
        /// Ensures that <see cref="BaseAgendaItemElement{T}.IsInitialRaising"/> returns false if the element is not
        /// the initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_NotInitial_False()
        {
            // Get an object that inherits from BaseAgendaItemElement to use as the previous item.
            var previousActionItemMock = new Mock<BaseActionItem>();
            previousActionItemMock
                .Setup(previousActionItem => previousActionItem.Meeting)
                .Returns(MeetingModels.GetValidMeeting(999999));

            // Gets the element to run the test on.
            var baseElement = GetDerivedBaseAgendaItemElement();

            // Set the meeting raised at to be a different meeting to the meeting the element belongs to.
            baseElement.CarriedOverFrom = previousActionItemMock.Object;

            // Make sure this is the initial meeting.
            Assert.IsFalse(baseElement.IsInitialRaising);
        }

        /// <summary>
        /// Gets a <see cref="BaseAgendaItemElement{T}"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseAgendaItemElement{T}"/>.</returns>
        private static BaseAgendaItemElement<BaseActionItem> GetDerivedBaseAgendaItemElement()
        {
            var baseElementMock = new Mock<BaseAgendaItemElement<BaseActionItem>>();

            // Set up virtual properties so they are not null and can be changed.
            baseElementMock.SetupProperty(baseAgendaItemElement => baseAgendaItemElement.CarriedOverFrom);

            // Assign a sample meeting to the derived base.
            baseElementMock
                .Setup(baseAgendaItemElement => baseAgendaItemElement.Meeting)
                .Returns(MeetingModels.GetValidMeeting());

            return baseElementMock.Object;
        }
    }
}
