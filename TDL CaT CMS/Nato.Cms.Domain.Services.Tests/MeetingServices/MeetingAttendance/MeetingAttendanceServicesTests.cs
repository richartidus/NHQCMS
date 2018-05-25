using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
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
            var meetingAttendee = new MeetingAttendee
            {
                Id = It.IsAny<int>(),
                Meeting = new Meeting(
                        1,
                        new DateTime(1995, 6, 6),
                        new DateTime(2005, 6, 6),
                        new Group(
                            "Group")),
                User = UserModels.GetValidUser(1)
            };

            Assert.AreEqual(MeetingAttendanceStatus.NotGoing, service.GetAttendanceStatus(meetingAttendee, meeting));
        }

        /// <summary>
        /// Ensures that if the provided <see cref="User"/> is included within the
        /// <see cref="Meeting.Attendees"/> list, <see cref="MeetingAttendanceStatus.Going"/> is returned.
        /// </summary>
        [TestMethod]
        public void GetAttendanceStatus_IfUserInAttendees_ReturnsGoing()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meetingAttendee = new MeetingAttendee
            {
                Id = 1,
                Meeting = MeetingModels.GetValidMeeting(1),
                User = UserModels.GetValidUser(1)
            };

            Assert.AreEqual(MeetingAttendanceStatus.NotGoing, service.GetAttendanceStatus(meetingAttendee, meetingAttendee.Meeting));
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not a member of the <see cref="Group"/>, a
        /// <see cref="UserCannotAttendMeetingException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserNotInGroup_ThrowsUserCannotAttendMeetingException()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meetingAttendee = new MeetingAttendee
            {
                Id = It.IsAny<int>(),
                Meeting = new Meeting(
                        1,
                        new DateTime(1995, 6, 6),
                        new DateTime(2005, 6, 6),
                        new Group(
                            "Group")),
                User = UserModels.GetValidUser(1)
            };
            var meeting = new Mock<Meeting>();
            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>());

            try
            {
                service.ChangeAttendanceStatus(meetingAttendee, meeting.Object, MeetingAttendanceStatus.Going);
                Assert.Fail($"{nameof(UserCannotAttendMeetingException)} not thrown.");
            }
            catch (UserCannotAttendMeetingException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> has set their attendance status to
        /// <see cref="MeetingAttendanceStatus.Going"/>, they are added to the
        /// <see cref="Meeting.Attendees"/> list.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserIsGoing_AddsUser()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meetingAttendee = new MeetingAttendee
            {
                Id = It.IsAny<int>(),
                Meeting = new Meeting(
                        1,
                        new DateTime(1995, 6, 6),
                        new DateTime(2005, 6, 6),
                        new Group(
                            "Group")),
                User = UserModels.GetValidUser(2)
            };
            var meeting = new Mock<Meeting>();
            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>()
            {
                new Account(1) { User = meetingAttendee.User, Status = AccountStatus.Activated }
            });
            meeting.Setup(mockMeeting => mockMeeting.Attendees.Contains(It.IsAny<MeetingAttendee>())).Returns(false);

            service.ChangeAttendanceStatus(meetingAttendee, meeting.Object, MeetingAttendanceStatus.Going);

            meeting.Verify(mockMeeting => mockMeeting.Attendees.Add(meetingAttendee), Times.Once);
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not going to the <see cref="Meeting"/>,
        /// the <see cref="User"/> is removed from the attendance list.
        /// </summary>
        [TestMethod]
        public void ChangeAttendanceStatus_GivenUserIsNotGoing_RemovesUser()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meeting = new Mock<Meeting>(MockBehavior.Loose);
            meeting.SetupAllProperties();
            meeting.Object.Attendees = new List<MeetingAttendee>()
            {
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(1995, 6, 6),
                        new DateTime(2005, 6, 6),
                        new Group(
                           "Group")),
                    User = UserModels.GetValidUser(1)
                },
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(2005, 6, 6),
                        new DateTime(2015, 6, 6),
                        new Group(
                            "Group")),
                    User = UserModels.GetValidUser(2)
                },
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(2015, 6, 6),
                        new DateTime(2025, 6, 6),
                        new Group(
                            "Group")),
                    User = UserModels.GetValidUser(3)
                }
            };
            var meetingAttendee = meeting.Object.Attendees.First();

            meeting.Setup(mockMeeting => mockMeeting.Group.Accounts).Returns(new List<Account>()
            {
                new Account(1) { User = meetingAttendee.User, Status = AccountStatus.Activated }
            });

            service.ChangeAttendanceStatus(meetingAttendee, meeting.Object, MeetingAttendanceStatus.NotGoing);

            Assert.IsFalse(meeting.Object.Attendees.Contains(meetingAttendee));
        }

        /// <summary>
        /// Ensures that the method returns the attendees for a specific meeting.
        /// </summary>
        [TestMethod]
        public void GetAttendees_GivenMeetingWithAttendees_ReturnsAttendees()
        {
            var service = new MeetingAttendanceService(_unitOfWork.Object);
            var meeting = new Mock<Meeting>(MockBehavior.Loose);
            meeting.SetupAllProperties();
            meeting.Object.Attendees = new List<MeetingAttendee>()
            {
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(1995, 6, 6),
                        new DateTime(2005, 6, 6),
                        new Group(
                            "Group")),
                    User = UserModels.GetValidUser(1)
                },
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(2005, 6, 6),
                        new DateTime(2015, 6, 6),
                        new Group(
                            "Group")),
                    User = UserModels.GetValidUser(2)
                },
                new MeetingAttendee
                {
                    Id = It.IsAny<int>(),
                    Meeting = new Meeting(
                        1,
                        new DateTime(2015, 6, 6),
                        new DateTime(2025, 6, 6),
                        new Group(
                            "Group")),
                    User = UserModels.GetValidUser(3)
                }
            };

            var attendees = service.GetAttendees(meeting.Object);
            Assert.AreEqual(meeting.Object.Attendees, attendees);
        }
    }
}
