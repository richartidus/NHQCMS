using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Tests for the <see cref="MeetingCalendarEvent"/> class.
    /// </summary>
    [TestClass]
    public class MeetingCalendarEventTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var meetingEvent = new MeetingCalendarEvent(null);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("meeting", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.Id"/> is set when a <see cref="Meeting"/> is provided.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsMeetingIdAsEventId()
        {
            const int meetingId = 6;
            var meeting = MeetingModels.GetValidMeeting(meetingId);

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(meetingId, meetingEvent.Id);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.Location"/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsLocationAsLocation()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(meeting.Location, meetingEvent.Location);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.StartTime"/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsStartTimeAsStartTime()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(meeting.Start, meetingEvent.StartTime);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.EndTime"/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsEndTimeAsEndTime()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(meeting.End, meetingEvent.EndTime);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.EventType"/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsEventType()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(CalendarEventType.Meeting, meetingEvent.EventType);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.EventScope "/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsEventScope()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(CalendarEventScope.Meeting, meetingEvent.EventScope);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseCalendarEvent.Author"/> is set correctly.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsAuthor()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.AreEqual(meeting.Group.Name, meetingEvent.Author);
        }

        /// <summary>
        /// Ensures that constructing the object sets the <see cref="ICalendarEvent.IsAllDay"/> property to true.
        /// </summary>
        [TestMethod]
        public void MeetingCalendarEvent_GivenMeeting_SetsAllDayToTrue()
        {
            var meeting = MeetingModels.GetValidMeeting();

            var meetingEvent = new MeetingCalendarEvent(meeting);

            Assert.IsTrue(meetingEvent.IsAllDay);
        }
    }
}
