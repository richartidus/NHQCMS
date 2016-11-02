using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers
{
    /// <summary>
    /// Interface for interacting with a calendar storage mechanism.
    /// </summary>
    public interface ICalendarHandler
    {
        /// <summary>
        /// Creates the calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to create.</param>
        void CreateEvent(ICalendarEvent calendarEvent);
    }
}
