using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Represents a SharePoint Calendar Event.
    /// </summary>
    [DataContract]
    public abstract class BaseCalendarEvent : ICalendarEvent
    {
        /// <summary>
        /// Gets or sets the title of the Calendar Event.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the location of the Calendar Event.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the start time of the Calendar Event.
        /// </summary>
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the Calendar Event.
        /// </summary>
        public DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets the event type of the Calendar Event.
        /// </summary>
        public CalendarEventType EventType { get; set; }
    }
}