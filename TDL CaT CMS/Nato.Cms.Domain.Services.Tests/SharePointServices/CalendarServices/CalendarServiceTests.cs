using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.MeetingServices;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions;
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
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IMeetingService> _meetingService;

        /// <summary>
        /// Mock meeting repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Meeting>> _mockMeetingRepo;

        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Setups the testing environment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _calendarHandler = new Mock<ICalendarHandler>();
            _meetingService = new Mock<IMeetingService>();
            _calendarEvent = CalendarEventModels.GetMockValidCalendarEvent();
            _calendarHandler.Setup(handler => handler.GetEvents(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(new List<ICalendarEvent>()
            {
               CalendarEventModels.GetMockValidCalendarEvent(2).Object,
               CalendarEventModels.GetMockValidCalendarEvent(3).Object,
               CalendarEventModels.GetMockValidCalendarEvent(4).Object
            });

            var meetings = new List<Meeting>()
            {
                MeetingModels.GetValidMeeting(),
                MeetingModels.GetValidMeeting(),
                MeetingModels.GetValidMeeting()
            };

            _mockMeetingRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Meeting>, Meeting>(meetings);
            _mockUnitOfWork.RegisterMockRepository(_mockMeetingRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null service is passed into the constructor.
        /// </summary>
        [TestMethod]
        public void CalendarService_GivenNullService_ThrowsArgumentNullException()
        {
            try
            {
                var sharePointCalendarService = new CalendarService(
                    null,
                    UnitOfWorkMocker.MockUnitOfWork().Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarHandler", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if a null UnitOfWork is passed into the constructor.
        /// </summary>
        [TestMethod]
        public void CalendarService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var sharePointCalendarService = new CalendarService(
                    MockObject.Get<ICalendarHandler>(),
                    null,
                    _meetingService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="CalendarService.GetCalendarEvents"/> returns the
        /// <see cref="MeetingCalendarEvent"/> models for the <see cref="Meeting"/>.
        /// </summary>
        [TestMethod]
        public void GetMeetingEvents_ReturnsMeetings()
        {
            var calendarService = new CalendarService(
                MockObject.Get<ICalendarHandler>(),
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            var meetingEvents = calendarService.GetCalendarEvents(UserModels.GetValidUser(), DateTime.UtcNow.AddYears(-10), DateTime.UtcNow.AddYears(10));

            var expectedMeetings = UnitOfWorkMocker.MockUnitOfWork().Object.GetRepository<Meeting>().Get();

            foreach (var meeting in expectedMeetings)
            {
                Assert.IsTrue(meetingEvents.Any(meetingEvent => meetingEvent.Id == meeting.Id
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
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            try
            {
                service.CreateCalendarEvent(null);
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
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.StartTime).Returns(DateTimeOffset.UtcNow);
            _calendarEvent.Setup(mockEvent => mockEvent.EndTime).Returns(DateTimeOffset.UtcNow.AddHours(-1));

            try
            {
                service.CreateCalendarEvent(_calendarEvent.Object);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(_calendarEvent.Object.StartTime)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="ICalendarEvent.EventScope"/>
        /// is not <see cref="CalendarEventScope.Calendar"/>.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenInvalidScope_ThrowsModelInvalidException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.EventScope).Returns(CalendarEventScope.Meeting);

            try
            {
                service.CreateCalendarEvent(_calendarEvent.Object);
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
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            service.CreateCalendarEvent(_calendarEvent.Object);

            _calendarHandler.Verify(handler => handler.CreateEvent(_calendarEvent.Object), Times.Once);
        }

        /// <summary>
        /// Ensures that if a <see cref="ICalendarEvent.IsAllDay"/> property is set to true, the validation
        /// permits the <see cref="ICalendarEvent.StartTime"/> and <see cref="ICalendarEvent.EndTime"/> being
        /// on the same day.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenAllDay_AllowsStartAndEndTimeSame()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.IsAllDay).Returns(true);
            _calendarEvent.Setup(mockEvent => mockEvent.StartTime).Returns(DateTime.UtcNow.Date);
            _calendarEvent.Setup(mockEvent => mockEvent.EndTime).Returns(DateTime.UtcNow.Date);

            service.CreateCalendarEvent(_calendarEvent.Object);

            _calendarHandler.Verify(handler => handler.CreateEvent(_calendarEvent.Object), Times.Once);
        }

        /// <summary>
        /// Ensures that if a <see cref="ICalendarEvent.IsAllDay"/> property is set to true, the validation
        /// will throw a <see cref="ModelInvalidException"/> if the <see cref="ICalendarEvent.StartTime"/> date
        /// is set to after the <see cref="ICalendarEvent.EndTime"/> date.
        /// </summary>
        [TestMethod]
        public void CreateEvent_GivenAllDayAndStartDateAfterEndDate_ThrowsModelInvalidException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            _calendarEvent.Setup(mockEvent => mockEvent.IsAllDay).Returns(true);
            _calendarEvent.Setup(mockEvent => mockEvent.StartTime).Returns(DateTime.UtcNow.AddDays(1).Date);
            _calendarEvent.Setup(mockEvent => mockEvent.EndTime).Returns(DateTime.UtcNow.Date);

            try
            {
                service.CreateCalendarEvent(_calendarEvent.Object);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException modelInvalidException)
            {
                Assert.IsTrue(modelInvalidException.ModelErrors.ContainsKey(nameof(_calendarEvent.Object.StartTime)));
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User.Status"/> is set to <see cref="Statuses.NATO"/>,
        /// the <see cref="ICalendarHandler.GetEvents"/> method is used to retrieve calendar events.
        /// </summary>
        [TestMethod]
        public void GetCalendarEvents_GivenUserIsNato_ReturnsHandlerEvents()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var expectedEvents = _calendarHandler.Object.GetEvents(DateTime.UtcNow, DateTime.UtcNow, It.IsAny<bool>());
            var user = UserModels.GetValidUser();
            user.Status = Statuses.NATO;

            var events = service.GetCalendarEvents(user, DateTime.UtcNow.AddYears(-1), DateTime.UtcNow.AddYears(1));

            foreach (var handlerEvent in expectedEvents)
            {
                Assert.IsTrue(events.Contains(handlerEvent));
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="CalendarEventScope"/> is <see cref="CalendarEventScope.Calendar"/>,
        /// then the <see cref="ICalendarHandler.GetEvent(int)"/> is called.
        /// </summary>
        [TestMethod]
        public void GetCalendarEvent_GivenEventScopeNato_GetsCalendarEvent()
        {
            const int eventId = 1;
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser();
            user.Status = Statuses.NATO;

            var calendarEvent = service.GetCalendarEvent(eventId, CalendarEventScope.Calendar, user);

            _calendarHandler.Verify(handler => handler.GetEvent(eventId, It.IsAny<bool>()));
        }

        /// <summary>
        /// Ensures that if the <see cref="CalendarEventScope"/> is set to <see cref="CalendarEventScope.Meeting"/>,
        /// and the provided <see cref="User"/> does not have any active <see cref="Group"/> entities with
        /// <see cref="Meeting"/> entities assigned, a <see cref="CalendarEventNotFoundException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void GetCalendarEvent_GivenEventScopeNotNatoAndUserHasNoMeeting_ThrowsCalendarEventNotFoundException()
        {
            const int eventId = 1;
            const int userId = 1;
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser(userId, new List<Account>());

            try
            {
                var calendarEvent = service.GetCalendarEvent(eventId, CalendarEventScope.Meeting, user);
                Assert.Fail($"{nameof(CalendarEventNotFoundException)} not thrown.");
            }
            catch (CalendarEventNotFoundException)
            {
                // Test passed.
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided as a constructor argument.
        /// </summary>
        [TestMethod]
        public void UpdateEvent_GivenNull_ThrowsArgumentNullException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);

            try
            {
                service.UpdateCalendarEvent(null, MockObject.Get<User>());
                Assert.Fail($"{nameof(ArgumentNullException)} exception not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarEvent", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="CalendarAccessDeniedException"/> is thrown if the user attempts to update
        /// a <see cref="ICalendarEvent"/> with the scope set to <see cref="CalendarEventScope.Meeting"/>.
        /// </summary>
        [TestMethod]
        public void UpdateEvent_GivenMeetingScope_ThrowsCalendarAccessDeniedException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1);
            calendarEvent.Setup(mockEvent => mockEvent.EventScope).Returns(CalendarEventScope.Meeting);

            try
            {
                service.UpdateCalendarEvent(calendarEvent.Object, MockObject.Get<User>());
                Assert.Fail($"{nameof(CalendarAccessDeniedException)} exception not thrown.");
            }
            catch (CalendarAccessDeniedException)
            {
                // Test passed.
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if the <see cref="ICalendarEvent"/>
        /// parameter is null.
        /// </summary>
        [TestMethod]
        public void DeleteCalendarEvent_GivenNullEvent_ThrowsArgumentNullException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser();

            try
            {
                service.DeleteCalendarEvent(null, user);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("calendarEvent", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if the parameter is null.
        /// </summary>
        [TestMethod]
        public void DeleteCalendarEvent_GivenNullUser_ThrowsArgumentNullException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1);

            try
            {
                service.DeleteCalendarEvent(calendarEvent.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> cannot edit the <see cref="ICalendarEvent"/>,
        /// a <see cref="CalendarAccessDeniedException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void DeleteCalendarEvent_GivenUserCannotEdit_ThrowsCalendarAccessDeniedException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser();
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1);
            calendarEvent.Setup(mockEvent => mockEvent.UserCanModify(It.IsAny<User>())).Returns(false);

            try
            {
                service.DeleteCalendarEvent(calendarEvent.Object, user);
                Assert.Fail($"{nameof(CalendarAccessDeniedException)} not thrown.");
            }
            catch (CalendarAccessDeniedException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="ICalendarEvent.EventScope"/> is not <see cref="CalendarEventScope.Calendar"/>,
        /// a <see cref="CalendarAccessDeniedException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void DeleteCalendarEvent_GivenUserCanEditAndMeetingScope_ThrowsCalendarAccessDeniedException()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser();
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1);
            calendarEvent.Setup(mockEvent => mockEvent.UserCanModify(It.IsAny<User>())).Returns(true);
            calendarEvent.Setup(mockEvent => mockEvent.EventScope).Returns(CalendarEventScope.Meeting);

            try
            {
                service.DeleteCalendarEvent(calendarEvent.Object, user);
                Assert.Fail($"{nameof(CalendarAccessDeniedException)} not thrown.");
            }
            catch (CalendarAccessDeniedException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="ICalendarEvent"/> is valid, the event is deleted successfully.
        /// </summary>
        [TestMethod]
        public void DeleteCalendarEvent_GivenValidEvent_DeleteEventCalled()
        {
            var service = new CalendarService(
                _calendarHandler.Object,
                UnitOfWorkMocker.MockUnitOfWork().Object,
                _meetingService.Object);
            var user = UserModels.GetValidUser();
            var calendarEvent = CalendarEventModels.GetMockValidCalendarEvent(1);
            calendarEvent.Setup(mockEvent => mockEvent.UserCanModify(It.IsAny<User>())).Returns(true);

            service.DeleteCalendarEvent(calendarEvent.Object, user);

            _calendarHandler.Verify(handler => handler.DeleteEvent(calendarEvent.Object), Times.Once);
        }
    }
}
