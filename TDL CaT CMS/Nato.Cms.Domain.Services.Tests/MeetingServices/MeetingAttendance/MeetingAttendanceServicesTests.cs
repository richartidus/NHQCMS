using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Exceptions;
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
        /// Service for interacting with <see cref="Meeting"/> entities.
        /// </summary>
        private MeetingAttendeeService _attendeeService;

        /// <summary>
        /// The mock repository for testing.
        /// </summary>
        private Mock<GenericRepository<MeetingAttendee>> _mockRepository;

        /// <summary>
        /// Setup the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork()
                .WithRepository(UnitOfWorkMocker.MockMeetingSetup);
            _mockRepository = new Mock<GenericRepository<MeetingAttendee>>();
            _unitOfWork.Setup(u => u.GetRepository<MeetingAttendee>()).Returns(_mockRepository.Object);
            _attendeeService = new MeetingAttendeeService(_unitOfWork.Object);
        }

        /// <summary>
        /// Generates a list of <see cref="MeetingAttendee"/>s.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="MeetingAttendee"/>s.</returns>
        public List<MeetingAttendee> GenerateMeetingAttendeeList()
        {
            return new List<MeetingAttendee>()
            {
                GenerateMeetingAttendee(1),
                GenerateMeetingAttendee(2),
                GenerateMeetingAttendee(3)
            };
        }

        /// <summary>
        /// generates a single <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="User"/> to get</param>
        /// <returns>A <see cref="MeetingAttendee"/>.</returns>
        public MeetingAttendee GenerateMeetingAttendee(int id)
        {
            return new MeetingAttendee
            {
                Id = id,
                Meeting = new Meeting(
                        1,
                        new DateTime(2015, 6, 6),
                        new DateTime(2025, 6, 6),
                        new Group(
                            "Group")),
                User = UserModels.GetValidUser(id)
            };
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null
        /// is provided to the constructor.
        /// </summary>
        [TestMethod]
        public void MeetingAttendeeService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var meetingAttendeeService = new MeetingAttendeeService(null);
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
            var user = UserModels.GetValidUser(10000);
            var meeting = MeetingModels.GetValidMeeting(1);

            Assert.AreEqual(MeetingAttendanceStatus.NotGoing, _attendeeService.GetAttendanceStatus(user, meeting));
        }

        /// <summary>
        /// Ensures that if the provided <see cref="User"/> is included within the
        /// <see cref="Meeting.Attendees"/> list, <see cref="MeetingAttendanceStatus.Going"/> is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatus_IfUserInAttendees_ReturnsGoing()
        {
            var meetingAttendee = GenerateMeetingAttendee(1);

            meetingAttendee.Meeting = new Meeting(
                1,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(1),
                new Group("defaultGroup"),
                1);

            meetingAttendee.Meeting.Attendees = new List<MeetingAttendee>();
            meetingAttendee.Meeting.Attendees = GenerateMeetingAttendeeList();

            Assert.AreEqual(MeetingAttendanceStatus.Going, _attendeeService.GetAttendanceStatus(
                meetingAttendee.User, meetingAttendee.Meeting));
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not a member of the <see cref="Group"/>, a
        /// <see cref="UserCannotAttendMeetingException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserNotInGroup_ThrowsUserCannotAttendMeetingException()
        {
            var meetingAttendee = GenerateMeetingAttendee(1);
            var meeting = new Mock<Meeting>();
            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>());

            try
            {
                _attendeeService.SetAttending(meetingAttendee);
                Assert.Fail($"{nameof(UserCannotAttendMeetingException)} not thrown.");
            }
            catch (UserCannotAttendMeetingException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not going to the <see cref="Meeting"/>,
        /// the <see cref="User"/> is removed from the attendance list.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserIsNotGoing_RemovesUser()
        {
            var meeting = new Mock<Meeting>(MockBehavior.Loose);
            meeting.SetupAllProperties();
            meeting.Object.Attendees = GenerateMeetingAttendeeList();
            var meetingAttendee = meeting.Object.Attendees.First();
            meetingAttendee.Id = 1;
            meeting.Object.Attendees.First().Id = 1;

            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>()
            {
                new Account(1) { User = meetingAttendee.User, Status = AccountStatus.Activated }
            });

            _attendeeService.SetNotAttending(meetingAttendee);

            _mockRepository.Verify(repo => repo.Delete(It.IsAny<int>()));
        }

        /// <summary>
        /// Ensures that if the <see cref="MeetingAttendee"/> is going to the <see cref="Meeting"/>,
        /// the <see cref="MeetingAttendee"/> is added to the attendance list.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserIsGoing_AddsUser()
        {
            var user = UserModels.GetValidUser();
            var meeting = new Mock<Meeting>(MockBehavior.Loose);

            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>()
            {
                new Account(1) { User = user, Status = AccountStatus.Activated }
            });
            meeting.Setup(mockMeeting => mockMeeting.Attendees).Returns(new List<MeetingAttendee>());

            var meetingAttendee = new MeetingAttendee() { IsFirstMeeting = true, IsLastMeeting = true, Meeting = meeting.Object };
            meetingAttendee.User = user;

            _attendeeService.SetAttending(meetingAttendee);

            _mockRepository.Verify(repo => repo.Save(It.IsAny<MeetingAttendee>()));
        }
    }
}
