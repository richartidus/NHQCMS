using System;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// Represents a single calendar event
    /// </summary>
    public class DeleteUserCalendarEventItemRequest
    {
        /// <summary>
        /// Gets or sets the Id of the calendar event.
        /// </summary>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets title of the calendar event.
        /// </summary>
        public string EventTitle { get; set; }

        /// <summary>
        /// Gets or sets the start date of the calendar event.
        /// </summary>
        public DateTimeOffset EventStartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the calendar event.
        /// </summary>
        public DateTimeOffset EventEndDate { get; set; }

        /// <summary>
        /// Gets or sets the calendar event type.
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// Gets or sets the calendar event's author.
        /// </summary>
        public string EventAuthor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether event is all day or not.
        /// </summary>
        public bool IsAllDay { get; set; }
    }
}
