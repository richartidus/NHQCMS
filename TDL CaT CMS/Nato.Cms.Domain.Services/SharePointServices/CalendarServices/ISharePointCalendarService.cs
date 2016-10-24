using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Interface for interacting with a SharePoint calendar.
    /// </summary>
    public interface ISharePointCalendarService
    {
        /// <summary>
        /// Create a SharePoint Calendar.
        /// </summary>
        void CreateCalendar();

        /// <summary>
        /// Retrieve the <see cref="Meeting"/> events for a <see cref="User"/>.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="MeetingCalendarEvent"/> for.</param>
        /// <returns>Meeting Calendar Events for the provided <see cref="User"/>.</returns>
        IEnumerable<MeetingCalendarEvent> GetMeetingEvents(User user);
    }
}
