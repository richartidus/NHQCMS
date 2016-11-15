using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendanceService"/>.
    /// </summary>
    [TestClass]
    public class MeetingAttendanceServicesTests
    {
        /// <summary>
        /// Unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Setup the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork()
                .WithRepository(UnitOfWorkMocker.MockMeetingSetup);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null
        /// is provided to the constructor.
        /// </summary>
        [TestMethod]
        public void MeetingAttendanceService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var meetingAttendanceService = new MeetingAttendanceService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the provided <see cref="User"/> is not included within the
        /// <see cref="Meeting.Attendees"/> list, <see cref="MeetingAttendanceStatus.NotGoing"/> is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatus_IfUserNotInAttendees_ReturnsNotGoing()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meeting = MeetingModels.GetValidMeeting(1);
            var user = UserModels.GetValidUser(666);

            Assert.AreEqual(MeetingAttendanceStatus.NotGoing, service.GetAttendanceStatus(user, meeting));
        }

        /// <summary>
        /// Ensures that if the provided <see cref="User"/> is included within the
        /// <see cref="Meeting.Attendees"/> list, <see cref="MeetingAttendanceStatus.Going"/> is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatus_IfUserInAttendees_ReturnsGoing()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meeting = MeetingModels.GetValidMeeting(1);
            var user = meeting.Attendees.First();

            Assert.AreEqual(MeetingAttendanceStatus.Going, service.GetAttendanceStatus(user, meeting));
        }
    }
}
