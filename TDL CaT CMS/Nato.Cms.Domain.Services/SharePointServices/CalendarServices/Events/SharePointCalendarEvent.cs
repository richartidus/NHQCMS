using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Calendar event for a NATO user.
    /// </summary>
    public class SharePointCalendarEvent : BaseCalendarEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointCalendarEvent"/> class.
        /// </summary>
        /// <param name="user">User that has created the event.</param>
        /// <param name="eventType">The type of event.</param>
        public SharePointCalendarEvent(User user, CalendarEventType eventType)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }

            if (eventType == CalendarEventType.Meeting)
            {
                throw new ArgumentException(
                    $"'{nameof(CalendarEventType.Meeting)}' is not a valid event type for NATO user events.",
                    nameof(eventType));
            }

            User = user;
            EventType = eventType;
        }

        /// <summary>
        /// Gets the user that the event has been raised for.
        /// </summary>
        public User User { get; private set; }
    }
}
