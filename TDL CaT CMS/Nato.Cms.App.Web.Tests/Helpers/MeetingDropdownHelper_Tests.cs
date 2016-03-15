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
    /// Unit tests for the <see cref="MeetingDropdownHelper"/>.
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
        public void GetMeetings_PlannedMeetings_AreNotIncluded()
        {
            SetupMockedUnitOfWork(new Mock<GenericRepository<Meeting>>());
            var listOfMeetings = GetListOfMeetings();
            listOfMeetings.First().Status = MeetingStatus.Planned;
            var helper = new MeetingDropdownHelper(MockRepositoryFacade.Object);

            List<Meeting> meetings = helper.GetMeetings();

            if (meetings.Any(meeting => meeting.Status == MeetingStatus.Planned))
            {
                Assert.Fail("Planned meetings are included in the returned list.");
            }
        }

        /// <summary>
        /// Check that Meetings are returned from the database.
        /// </summary>
        [TestMethod]
        public void GetMeetings_FetchesMeetings_FromDatabase()
        {
            var meetingRepository = new Mock<GenericRepository<Meeting>>();
            SetupMockedUnitOfWork(meetingRepository);

            new MeetingDropdownHelper(MockRepositoryFacade.Object).GetMeetings();

            meetingRepository.Verify(
                repo => repo.Get(It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Example list of meetings that could come back from the Database.
        /// </summary>
        /// <returns>Two meetings.</returns>
        private static List<Meeting> GetListOfMeetings()
        {
            var listOfMeetings = new List<Meeting>
            {
                new Meeting(1, new DateTime(1999, 1, 1), new DateTime(1999, 2, 2), GroupModels.GetValidGroup()),
                new Meeting(2, new DateTime(1999, 1, 1), new DateTime(1999, 2, 2), GroupModels.GetValidGroup())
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
