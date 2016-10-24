using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Represents a SharePoint Calendar Event.
    /// </summary>
    [DataContract]
    public abstract class BaseCalendarEvent
    {
        /// <summary>
        /// Gets or sets the Id of the Calendar Event.
        /// </summary>
        public int Id { get; protected set; }

        /// <summary>
        /// Gets or sets the title of the Calendar Event.
        /// </summary>
        public string Title { get; protected set; }

        /// <summary>
        /// Gets or sets the location of the Calendar Event.
        /// </summary>
        public string Location { get; protected set; }

        /// <summary>
        /// Gets or sets the start time of the Calendar Event.
        /// </summary>
        public DateTimeOffset StartTime { get; protected set; }

        /// <summary>
        /// Gets or sets the end time of the Calendar Event.
        /// </summary>
        public DateTimeOffset EndTime { get; protected set; }

        /// <summary>
        /// Gets or sets the event type of the Calendar Event.
        /// </summary>
        public CalendarEventType EventType { get; protected set; }
    }
}