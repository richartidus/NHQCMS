using System;
using System.Runtime.Serialization;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Represents a SharePoint Calendar Event.
    /// </summary>
    [DataContract]
    public abstract class BaseCalendarEvent : ICalendarEvent
    {
        /// <summary>
        /// Gets or sets the Id of the event.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the event.
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the title of the Calendar Event.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the location of the Calendar Event.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the author of the Calendar Event.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the description of the Calendar Event.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time of the Calendar Event.
        /// </summary>
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the Calendar Event.
        /// </summary>
        public DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the event is an all-day event.
        /// </summary>
        public bool IsAllDay { get; set; }

        /// <summary>
        /// Gets or sets the event type of the Calendar Event.
        /// </summary>
        public CalendarEventType EventType { get; protected set; }

        /// <summary>
        /// Gets the scope of the Calendar Event.
        /// </summary>
        public CalendarEventScope EventScope => GetEventScope();

        /// <summary>
        /// Gets or sets a value indicating whether the user can view the <see cref="Meeting"/>.
        /// </summary>
        public bool IsAttendingMeeting { get; set; }

        /// <summary>
        /// Gets a boolean value as to whether the provided <see cref="User"/> can edit the event.
        /// </summary>
        /// <param name="user">User to determine whether they can edit the event.</param>
        /// <returns>Boolean value as to whether the provided <see cref="User"/> can edit the event.</returns>
        public abstract bool UserCanModify(User user);

        /// <summary>
        /// Returns the scope of the event.
        /// </summary>
        /// <returns>The scope of the event.</returns>
        private CalendarEventScope GetEventScope()
        {
            var scope = CalendarEventScope.Calendar;
            if (EventType == CalendarEventType.Meeting)
            {
                scope = CalendarEventScope.Meeting;
            }

            return scope;
        }
    }
}