using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Services.Tests.MeetingServices.MeetingAttendance.Extensions
{
    /// <summary>
    /// Unit tests for <see cref="MeetingAttendeeExtensions"/>
    /// </summary>
    [TestClass]
    public class MeetingAttendeeExtensionsTests
    {
        /// <summary>
        /// Meeting attendee to test the extension method with.
        /// </summary>
        private MeetingAttendee _attendee;

        /// <summary>
        /// Creates a <see cref="MeetingAttendee"/> for use in tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _attendee = new MeetingAttendee(1)
            {
                Meeting = new Mock<Meeting>().Object,
                User = new Mock<User>().Object,
            };
        }

        /// <summary>
        /// Ensures that when using the <see cref="MeetingAttendeeExtensions.MeetingAttendanceDisplayValue(MeetingAttendee)"/> method, it returns the correct value.
        /// </summary>
        [TestMethod]
        public void GetMeetingAttendanceDisplayValue_IsFirstMeeting_ReturnsFirstMeetingString()
        {
            _attendee.IsFirstMeeting = true;
            _attendee.IsLastMeeting = false;

            var returnString = _attendee.MeetingAttendanceDisplayValue();

            Assert.AreEqual("First meeting", returnString);
        }

        /// <summary>
        /// Ensures that when using the <see cref="MeetingAtttendanceDisplayValue"/> method, it returns the correct value.
        /// </summary>
        [TestMethod]
        public void GetMeetingAttendanceDisplayValue_IsLastMeeting_ReturnsLastMeetingString()
        {
            _attendee.IsFirstMeeting = false;
            _attendee.IsLastMeeting = true;

            var returnString = _attendee.MeetingAttendanceDisplayValue();

            Assert.AreEqual("Last meeting", returnString);
        }

        /// <summary>
        /// Ensures that when using the <see cref="MeetingAtttendanceDisplayValue"/> method, it returns the correct value.
        /// </summary>
        [TestMethod]
        public void GetMeetingAttendanceDisplayValue_IsFirstAndLastMeeting_ReturnsFirstAndLastMeetingString()
        {
            _attendee.IsFirstMeeting = true;
            _attendee.IsLastMeeting = true;

            var returnString = _attendee.MeetingAttendanceDisplayValue();

            Assert.AreEqual("First and last meeting", returnString);
        }

        /// <summary>
        /// Ensures that when using the <see cref="MeetingAtttendanceDisplayValue"/> method, it returns the correct value.
        /// </summary>
        [TestMethod]
        public void GetMeetingAttendanceDisplayValue_IsNeitherFirstOrLastMeeting_ReturnsEmptyString()
        {
            _attendee.IsFirstMeeting = false;
            _attendee.IsLastMeeting = false;

            var returnString = _attendee.MeetingAttendanceDisplayValue();

            Assert.AreEqual(string.Empty, returnString);
        }
    }
}
