using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Interface for interaction with a calendar.
    /// </summary>
    public interface ICalendarService
    {
        /// <summary>
        /// Retrieve the <see cref="Meeting"/> events for a <see cref="User"/>.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="MeetingCalendarEvent"/> for.</param>
        /// <returns>Meeting Calendar Events for the provided <see cref="User"/>.</returns>
        IEnumerable<MeetingCalendarEvent> GetMeetingEvents(User user);

        /// <summary>
        /// Creates the calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to create.</param>
        void CreateEvent(ICalendarEvent calendarEvent);
    }
}
