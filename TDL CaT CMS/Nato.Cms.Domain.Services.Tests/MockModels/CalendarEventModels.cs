using System;
using Moq;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.Domain.Services.Tests.MockModels
{
    /// <summary>
    /// Mock <see cref="ICalendarEvent"/> models for use in tests.
    /// </summary>
    public static class CalendarEventModels
    {
        /// <summary>
        /// Constructs and returns a mock <see cref="ICalendarEvent"/> for use in tests.
        /// </summary>
        /// <returns>Mock <see cref="ICalendarEvent"/>.</returns>
        public static Mock<ICalendarEvent> GetMockValidCalendarEvent()
        {
            var calendarEvent = new Mock<ICalendarEvent>();
            calendarEvent.Setup(mockEvent => mockEvent.Title).Returns("Example Calendar Event");
            calendarEvent.Setup(mockEvent => mockEvent.Description).Returns("Calendar Event Description");
            calendarEvent.Setup(mockEvent => mockEvent.EventType).Returns(CalendarEventType.Leave);
            calendarEvent.Setup(mockEvent => mockEvent.EventScope).Returns(CalendarEventScope.Nato);
            calendarEvent.Setup(mockEvent => mockEvent.Location).Returns("Example Location");
            calendarEvent.Setup(mockEvent => mockEvent.StartTime).Returns(DateTimeOffset.UtcNow);
            calendarEvent.Setup(mockEvent => mockEvent.EndTime).Returns(DateTimeOffset.UtcNow.AddHours(1));

            return calendarEvent;
        }
    }
}
