using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Calendar event for a NATO user.
    /// </summary>
    public class NatoUserCalendarEvent : BaseCalendarEvent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoUserCalendarEvent"/> class.
        /// </summary>
        /// <param name="user">User that has created the event.</param>
        public NatoUserCalendarEvent(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }

            User = user;
        }

        /// <summary>
        /// Gets the user that the event has been raised for.
        /// </summary>
        public User User { get; private set; }
    }
}
