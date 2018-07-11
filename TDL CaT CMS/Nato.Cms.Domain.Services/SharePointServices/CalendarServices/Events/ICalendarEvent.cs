using System;
using Nato.Cms.Domain.Models;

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
        /// Gets or sets the Id of the group the calendar event is for (if one).
        /// </summary>
        int? GroupId { get; set; }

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
        /// Gets or sets the author of the event.
        /// </summary>
        string Author { get; set; }

        /// <summary>
        /// Gets or sets the start time of the event.
        /// </summary>
        DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the event.
        /// </summary>
        DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the event is an all-day event.
        /// </summary>
        bool IsAllDay { get; set; }

        /// <summary>
        /// Gets the event type for the event.
        /// </summary>
        CalendarEventType EventType { get; }

        /// <summary>
        /// Gets the event scope for the event.
        /// </summary>
        CalendarEventScope EventScope { get; }

        /// <summary>
        /// Gets or sets a value indicating whether a user can only view the meeting.
        /// </summary>
        bool IsAttendingMeeting { get; set; }

        /// <summary>
        /// Gets a boolean value as to whether the provided <see cref="User"/> can edit the event.
        /// </summary>
        /// <param name="user">User to determine whether they can edit the event.</param>
        /// <returns>Boolean value as to whether the provided <see cref="User"/> can edit the event.</returns>
        bool UserCanModify(User user);
    }
}
