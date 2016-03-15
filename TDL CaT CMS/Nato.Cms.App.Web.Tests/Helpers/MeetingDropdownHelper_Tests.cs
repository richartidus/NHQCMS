using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Unit tests for the <see cref="MeetingSelectListHelper"/>.
    /// </summary>
    [TestClass]
    public class MeetingDropdownHelper_Tests
    {
        /// <summary>
        /// Only return Meetings on or after this date.
        /// </summary>
        private readonly DateTime _meetingDateTimeCutoff = new DateTime(2011, 10, 16);

        /// <summary>
        /// Gets or sets the mock unit of work.
        /// </summary>
        private Mock<UnitOfWork> MockRepositoryFacade { get; set; }

        /// <summary>
        /// Ensure that when returning meetings, that none of the Planned meetings are returned.
        /// </summary>
        [TestMethod]
        public void GetMeetingsAfterCutOffDate_FetchesMeetings_PlannedMeetingsAreNotIncluded()
        {
            SetupMockedUnitOfWork(new Mock<GenericRepository<Meeting>>());

            var helper = new MeetingSelectListHelper(MockRepositoryFacade.Object);

            var meetings = helper.GetMeetingsAfterCutOffDate();

            if (meetings.Any(meeting => meeting.Status == MeetingStatus.Planned))
            {
                Assert.Fail("Planned meetings are included in the returned list.");
            }
        }

        /// <summary>
        /// Check that Meetings are returned from the database.
        /// </summary>
        [TestMethod]
        public void GetMeetingsAfterCutOffDate_FetchesMeetings_FromDatabase()
        {
            var meetingRepository = new Mock<GenericRepository<Meeting>>();
            SetupMockedUnitOfWork(meetingRepository);

            new MeetingSelectListHelper(MockRepositoryFacade.Object).GetMeetingsAfterCutOffDate();

            meetingRepository.Verify(
                repo => repo.Get(It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Ensure that meetings are only returned after the specified date.
        /// </summary>
        [TestMethod]
        public void GetMeetingsAfterCutOffDate_FetchesMeetings_OnlyAfterCertainDate()
        {
            SetupMockedUnitOfWork(new Mock<GenericRepository<Meeting>>());
            var helper = new MeetingSelectListHelper(MockRepositoryFacade.Object);

            var meetings = helper.GetMeetingsAfterCutOffDate();

            Assert.IsFalse(meetings.Any(meeting => meeting.Start < _meetingDateTimeCutoff));
        }

        /// <summary>
        /// Ensure that older meetings are returned when GetMeetings are called.
        /// </summary>
        [TestMethod]
        public void GetMeetingsWithoutCutOffDate_FetchesMeetings_WithoutCutOffDate()
        {
            SetupMockedUnitOfWork(new Mock<GenericRepository<Meeting>>());
            var helper = new MeetingSelectListHelper(MockRepositoryFacade.Object);

            var meetings = helper.GetMeetingsWithoutCutOffDate();

            Assert.IsTrue(meetings.Any(meeting => meeting.Start < _meetingDateTimeCutoff));
        }

        /// <summary>
        /// Ensure that the meetings returned are ordered by descending.
        /// </summary>
        [TestMethod]
        public void GetMeetingsWithoutCutOffDate_GivenMeetings_OrderByDescending()
        {
            SetupMockedUnitOfWork(new Mock<GenericRepository<Meeting>>());
            var helper = new MeetingSelectListHelper(MockRepositoryFacade.Object);

            var meetings = helper.GetMeetingsWithoutCutOffDate();

            var endDate = DateTime.MaxValue;
            foreach (var meeting in meetings)
            {
                if (meeting.End < endDate)
                {
                    endDate = meeting.End;
                }
                else
                {
                    Assert.Fail("Not ordered in descending order.");
                }
            }
        }

        /// <summary>
        /// Example list of meetings that could come back from the Database.
        /// </summary>
        /// <returns>Two meetings.</returns>
        private IEnumerable<Meeting> GetListOfMeetings()
        {
            var somePlannedMeeting = new Meeting(
                1,
                new DateTime(2011, 10, 11),
                new DateTime(2011, 10, 20),
                GroupModels.GetValidGroup())
            {
                Status = MeetingStatus.Planned
            };

            var listOfMeetings = new List<Meeting>
            {
                somePlannedMeeting,
                new Meeting(3, new DateTime(1999, 12, 11), new DateTime(1999, 12, 20), GroupModels.GetValidGroup()),
                new Meeting(2, new DateTime(2011, 11, 11), new DateTime(2011, 11, 20), GroupModels.GetValidGroup())
            };

            return listOfMeetings;
        }

        /// <summary>
        /// Populate the MockRepositoryFacade with a mocked repository.
        /// </summary>
        /// <param name="meetingRepository">The Mocked Meeting repository.</param>
        private void SetupMockedUnitOfWork(Mock<GenericRepository<Meeting>> meetingRepository)
        {
            meetingRepository
                .Setup(repo => repo.Get(It.IsAny<bool>()))
                .Returns(GetListOfMeetings());
            MockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
            MockRepositoryFacade.RegisterMockRepository(meetingRepository.Object);
        }
    }
}
