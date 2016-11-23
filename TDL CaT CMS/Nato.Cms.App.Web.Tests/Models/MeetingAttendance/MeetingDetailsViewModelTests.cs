using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingDetailsViewModel"/>.
    /// </summary>
    [TestClass]
    public class MeetingDetailsViewModelTests
    {
        /// <summary>
        /// Ensures that if null is provided to the view model, <see cref="ArgumentNullException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void MeetingDetailsViewModel_GivenNullMeeting_ThrowsArgumentNullException()
        {
            try
            {
                var viewModel = new MeetingDetailsViewModel(null, MeetingAttendanceStatus.Going);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("meeting", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="Meeting"/> is valid, properties of the
        /// <see cref="MeetingDetailsViewModel"/> are assigned to correctly.
        /// </summary>
        [TestMethod]
        public void MeetingDetailsViewModel_GivenMeeting_AssociatesProperties()
        {
            var meeting = MeetingModels.GetValidMeeting(2);

            var meetingViewModel = new MeetingDetailsViewModel(meeting, MeetingAttendanceStatus.Going);

            Assert.AreEqual(meeting.Id, meetingViewModel.MeetingId);
            Assert.AreEqual($"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting", meetingViewModel.MeetingName);
            Assert.AreEqual(meeting.Location, meetingViewModel.MeetingLocation);
            Assert.AreEqual(meeting.Host.Name, meetingViewModel.Host);
            Assert.AreEqual(meeting.Start, meetingViewModel.MeetingStartTime);
            Assert.AreEqual(meeting.End, meetingViewModel.MeetingEndTime);
            Assert.AreEqual(MeetingAttendanceStatus.Going, meetingViewModel.AttendanceStatus);
        }
    }
}
