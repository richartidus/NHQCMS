using System;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    public interface ICalendarEvent
    {
        string Title { get; set; }

        string Location { get; set; }

        DateTimeOffset StartTime { get; set; }

        DateTimeOffset EndTime { get; set; }

        CalendarEventType EventType { get; set; }
    }
}
