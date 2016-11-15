using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendanceIndexViewModel"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendanceIndexViewModelTests
    {
        /// <summary>
        /// Ensures that the <see cref="MeetingAttendanceIndexViewModel.HasMeeting"/> is set to false
        /// if the empty constructor method is used.
        /// </summary>
        [TestMethod]
        public void MeetingAttendanceIndexViewModel_GivenNoMeeting_SetsHasMeeting()
        {
            var viewModel = new MeetingAttendanceIndexViewModel();

            Assert.IsFalse(viewModel.HasMeeting);
            Assert.IsNull(viewModel.MeetingDetails);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendanceIndexViewModel.HasMeeting"/> is set to true
        /// if a <see cref="Meeting"/> is provided.
        /// </summary>
        [TestMethod]
        public void MeetingAttendanceIndexViewModel_GivenMeeting_SetsHasMeeting()
        {
            var meeting = MeetingModels.GetValidMeeting(1);

            var viewModel = new MeetingAttendanceIndexViewModel(meeting, MeetingAttendanceStatus.NotGoing);

            Assert.IsTrue(viewModel.HasMeeting);
            Assert.IsNotNull(viewModel.MeetingDetails);
        }
    }
}
