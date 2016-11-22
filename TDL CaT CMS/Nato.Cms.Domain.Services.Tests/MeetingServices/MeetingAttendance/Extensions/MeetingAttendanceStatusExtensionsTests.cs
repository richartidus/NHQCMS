using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Extensions;

namespace Nato.Cms.Domain.Services.Tests.MeetingServices.MeetingAttendance.Extensions
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendanceStatusExtensions"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendanceStatusExtensionsTests
    {
        /// <summary>
        /// Ensures that if the <see cref="Meeting.Status"/> is set to <see cref="MeetingStatus.Open"/>
        /// and the <see cref="MeetingAttendanceStatus"/> set to <see cref="MeetingAttendanceStatus.Going"/>,
        /// the correct value is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatusDisplayValue_GivenOpenMeetingAndGoing_ReturnsAttending()
        {
            const string expectedValue = "Attending";
            var meeting = MeetingModels.GetValidMeeting();
            meeting.Status = MeetingStatus.Open;

            var displayValue = MeetingAttendanceStatus.Going.GetAttendanceStatusDisplayValue(meeting);

            Assert.AreEqual(expectedValue, displayValue);
        }

        /// <summary>
        /// Ensures that if the <see cref="Meeting.Status"/> is set to <see cref="MeetingStatus.Open"/>
        /// and the <see cref="MeetingAttendanceStatus"/> set to <see cref="MeetingAttendanceStatus.NotGoing"/>,
        /// the correct value is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatusDisplayValue_GivenOpenMeetingAndNotGoing_ReturnsNotAttending()
        {
            const string expectedValue = "Not Attending";
            var meeting = MeetingModels.GetValidMeeting();
            meeting.Status = MeetingStatus.Open;

            var displayValue = MeetingAttendanceStatus.NotGoing.GetAttendanceStatusDisplayValue(meeting);

            Assert.AreEqual(expectedValue, displayValue);
        }

        /// <summary>
        /// Ensures that if the <see cref="Meeting.Status"/> is set to <see cref="MeetingStatus.Closed"/>
        /// and the <see cref="MeetingAttendanceStatus"/> set to <see cref="MeetingAttendanceStatus.Going"/>,
        /// the correct value is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatusDisplayValue_GivenClosedMeetingAndGoing_ReturnsAttended()
        {
            const string expectedValue = "Attended";
            var meeting = MeetingModels.GetValidMeeting();
            meeting.Status = MeetingStatus.Closed;

            var displayValue = MeetingAttendanceStatus.Going.GetAttendanceStatusDisplayValue(meeting);

            Assert.AreEqual(expectedValue, displayValue);
        }

        /// <summary>
        /// Ensures that if the <see cref="Meeting.Status"/> is set to <see cref="MeetingStatus.Closed"/>
        /// and the <see cref="MeetingAttendanceStatus"/> set to <see cref="MeetingAttendanceStatus.NotGoing"/>,
        /// the correct value is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatusDisplayValue_GivenClosedMeetingAndNotGoing_ReturnsNotAttended()
        {
            const string expectedValue = "Not Attended";
            var meeting = MeetingModels.GetValidMeeting();
            meeting.Status = MeetingStatus.Closed;

            var displayValue = MeetingAttendanceStatus.NotGoing.GetAttendanceStatusDisplayValue(meeting);

            Assert.AreEqual(expectedValue, displayValue);
        }
    }
}
