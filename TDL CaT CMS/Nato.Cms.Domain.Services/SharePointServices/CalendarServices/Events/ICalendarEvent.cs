using System;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Interface for a calendar event.
    /// </summary>
    public interface ICalendarEvent
    {
        /// <summary>
        /// Gets or sets the Id of the calendar event.
        /// </summary>
        int Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the calendar event.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Gets or sets the location of the event.
        /// </summary>
        string Location { get; set; }

        /// <summary>
        /// Gets or sets the description of the event.
        /// </summary>
        string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time of the event.
        /// </summary>
        DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the event.
        /// </summary>
        DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets the event type for the event.
        /// </summary>
        CalendarEventType EventType { get; }

        /// <summary>
        /// Gets the event scope for the event.
        /// </summary>
        CalendarEventScope EventScope { get; }
    }
}
