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
        /// Ensures that <see cref="BaseAgendaItemElement{T}.IsInitialRaising"/> returns true if the element is the
        /// initial raising.
        /// </summary>
        [TestMethod]
        public void IsInitialRaising_Initial_True()
        {
            // Gets the element to run the test on.
            var baseElement = GetDerivedBaseAgendaItemElement();

            // Set the meeting raised at to the same as the meeting the item is assigned to, causing this to be the
            // initial raising.
            baseElement.MeetingRaisedAt = baseElement.Meeting;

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
            // Gets the element to run the test on.
            var baseElement = GetDerivedBaseAgendaItemElement();

            // Set the meeting raised at to be a different meeting to the meeting the element belongs to.
            baseElement.MeetingRaisedAt = MeetingModels.GetValidMeeting(99999);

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
            baseElementMock.SetupProperty(baseAgendaItemElement => baseAgendaItemElement.MeetingRaisedAt);

            // Assign a sample meeting to the derived base.
            baseElementMock
                .Setup(baseAgendaItemElement => baseAgendaItemElement.Meeting)
                .Returns(MeetingModels.GetValidMeeting());

            return baseElementMock.Object;
        }
    }
}
