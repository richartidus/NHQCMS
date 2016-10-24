using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using CmsGroup = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices
{
    /// <summary>
    /// Tests for the <see cref="SharePointCalendarServiceTests"/>.
    /// </summary>
    [TestClass]
    public class SharePointCalendarServiceTests
    {
        /// <summary>
        /// Web service for use in tests.
        /// </summary>
        private Mock<ISharePointWebService> _webService;

        /// <summary>
        /// Setups the testing enviorment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _webService = new Mock<ISharePointWebService>();
            _webService.Setup(service => service.ListExistsInWeb(It.IsAny<Web>(), It.IsAny<string>())).Returns(false);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the constructor.
        /// </summary>
        [TestMethod]
        public void SharePointCalendarService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var sharePointCalendarService = new SharePointCalendarService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("sharePointWebService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that creating the calendar retrieves the root <see cref="Web"/>.
        /// </summary>
        [TestMethod]
        public void CreateCalendar_GivenRequest_GetsRootWeb()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.GetRootWeb(), Times.Once);
        }

        /// <summary>
        /// Ensures that creating the calendar creates the <see cref="List"/>.
        /// </summary>
        [TestMethod]

        public void CreateCalendar_GivenRequest_CreatesList()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.CreateList(It.IsAny<Web>(), It.IsAny<ListCreationInformation>()), Times.Once);
        }

        /// <summary>
        /// Ensures that if the <see cref="List"/> already exists within the SharePoint, a new one is not created.
        /// </summary>
        [TestMethod]
        public void CreateCalendar_GivenListExists_DoesNotCreate()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);
            _webService.Setup(service => service.ListExistsInWeb(It.IsAny<Web>(), It.IsAny<string>())).Returns(true);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.CreateList(It.IsAny<Web>(), It.IsAny<ListCreationInformation>()), Times.Never);
        }

        /// <summary>
        /// Ensures that if the <see cref="List"/> does not exist within the SharePoint, a new one is created.
        /// </summary>
        [TestMethod]
        public void CreateCalendar_GivenListDoesNotExist_DoesCreate()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.CreateList(It.IsAny<Web>(), It.IsAny<ListCreationInformation>()), Times.Once);
        }

        /// <summary>
        /// Ensures that calling the <see cref="SharePointCalendarService.GetMeetingEvents(Models.User)"/> returns the
        /// <see cref="MeetingCalendarEvent"/> models for the <see cref="Meeting"/>.
        /// </summary>
        [TestMethod]
        public void GetMeetingEvents_GivenUser_ReturnsMeetings()
        {
            var accounts = new List<Account>()
            {
                AccountModels.GetValidAccount(AccountRole.HeadOfDelegation, 1),
                AccountModels.GetValidAccount(AccountRole.GroupManager, 2),
                AccountModels.GetValidAccount(AccountRole.User, 3)
            };
            var user = UserModels.GetValidUser();
            user.Accounts = accounts;

            var calendarService = new SharePointCalendarService(_webService.Object);

            var meetingEvents = calendarService.GetMeetingEvents(user);

            var expectedMeetings = accounts.SelectMany(account => account.Group.Meetings);

            foreach (var meeting in expectedMeetings)
            {
                Assert.IsTrue(meetingEvents.Any(meetingEvent => meetingEvent.Id == meeting.Id
                    && meetingEvent.StartTime == meeting.Start
                    && meetingEvent.EndTime == meeting.End));
            }
        }
    }
}
