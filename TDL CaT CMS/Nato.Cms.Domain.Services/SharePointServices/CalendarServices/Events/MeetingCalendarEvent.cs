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

            Id = meeting.Id;
            GroupId = meeting.GroupId;
            Title = $"{meeting.Group.Name} Meeting {meeting.Number}";
            Description = string.Empty;
            Location = meeting.Location;
            StartTime = meeting.Start;
            EndTime = meeting.End;
            Author = meeting.Group.Name;
            EventType = CalendarEventType.Meeting;
            IsAllDay = true;
        }

        /// <summary>
        /// Gets a boolean value as to whether the provided <see cref="User"/> can edit the event.
        /// </summary>
        /// <param name="user">User to determine whether they can edit the event.</param>
        /// <returns>Boolean value as to whether the provided <see cref="User"/> can edit the event.</returns>
        public override bool UserCanModify(User user)
        {
            return false;
        }
    }
}