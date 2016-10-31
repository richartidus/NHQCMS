using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Represents a meeting event
    /// </summary>
    public class MeetingCalendarEvent : BaseCalendarEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingCalendarEvent"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the event with.</param>
        public MeetingCalendarEvent(Meeting meeting)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting), "Meeting cannot be null.");
            }

            MeetingId = meeting.Id;
            Title = $"{meeting.Group.Name} Meeting {meeting.Number}";
            Description = string.Empty;
            Location = meeting.Location;
            StartTime = meeting.Start;
            EndTime = meeting.End;
            EventType = CalendarEventType.Meeting;
        }

        /// <summary>
        /// Gets the Id of the <see cref="Meeting"/> that the event is related to.
        /// </summary>
        public int MeetingId { get; private set; }
    }
}