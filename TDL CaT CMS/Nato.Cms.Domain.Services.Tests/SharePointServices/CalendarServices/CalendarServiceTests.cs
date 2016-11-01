using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers;
using Nato.Cms.Domain.Services.Tests.MockModels;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices
{
    /// <summary>
    /// Tests for the <see cref="CalendarServiceTests"/>.
    /// </summary>
    [TestClass]
    public class CalendarServiceTests
    {
        /// <summary>
        /// Calendar handler for use in tests.
        /// </summary>
        private Mock<ICalendarHandler> _calendarHandler;

        /// <summary>
        /// Calendar event for use in tests.
        /// </summary>
        private Mock<ICalendarEvent> _calendarEvent;

        /// <summary>
        /// Setups the testing environment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _calendarHandler = new Mock<ICalendarHandler>();
            _calendarEvent = CalendarEventModels.GetMockValidCalendarEvent();
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the constructor.
        /// </summary>
        [TestMethod]
        public void CalendarService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var sharePointCalendarService = new CalendarService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarHandler", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="CalendarService.GetMeetingEvents(User)"/> returns the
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

            var calendarService = new CalendarService(MockObject.Get<ICalendarHandler>());

            var meetingEvents = calendarService.GetMeetingEvents(user);

            var expectedMeetings = accounts.SelectMany(account => account.Group.Meetings);

            foreach (var meeting in expectedMeetings)
            {
                Assert.IsTrue(meetingEvents.Any(meetingEvent => meetingEvent.MeetingId == meeting.Id
                    && meetingEvent.StartTime == meeting.Start
                    && meetingEvent.EndTime == meeting.End));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided as a constructor
        /// argument.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenNull_ThrowsArgumentNullException()
        {
            var service = new CalendarService(_calendarHandler.Object);

            try
            {
                service.CreateEvent(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarEvent", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="ICalendarEvent.StartTime"/>
        /// and <see cref="ICalendarEvent.EndTime"/> dates are invalid.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenInvalidTime_ThrowsModelInvalidException()
        {
            var service = new CalendarService(_calendarHandler.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.StartTime).Returns(DateTimeOffset.UtcNow);
            _calendarEvent.Setup(mockEvent => mockEvent.EndTime).Returns(DateTimeOffset.UtcNow.AddHours(-1));

            try
            {
                service.CreateEvent(_calendarEvent.Object);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(_calendarEvent.Object.StartTime)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="ICalendarEvent.EventScope"/>
        /// is not <see cref="CalendarEventScope.Nato"/>.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenInvalidScope_ThrowsModelInvalidException()
        {
            var service = new CalendarService(_calendarHandler.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.EventScope).Returns(CalendarEventScope.Group);

            try
            {
                service.CreateEvent(_calendarEvent.Object);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(_calendarEvent.Object.EventScope)));
            }
        }

        /// <summary>
        /// Ensures that a valid <see cref="ICalendarEvent"/> provided calls the
        /// <see cref="ICalendarHandler.CreateEvent(ICalendarEvent)"/> method.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenValidModel_CreatesEvent()
        {
            var service = new CalendarService(_calendarHandler.Object);

            service.CreateEvent(_calendarEvent.Object);

            _calendarHandler.Verify(handler => handler.CreateEvent(_calendarEvent.Object), Times.Once);
        }
    }
}
