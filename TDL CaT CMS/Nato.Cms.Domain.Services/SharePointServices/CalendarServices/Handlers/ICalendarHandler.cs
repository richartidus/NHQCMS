using System;
using System.Collections.Generic;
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

        /// <summary>
        /// Updates the calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to update.</param>
        void UpdateEvent(ICalendarEvent calendarEvent);

        /// <summary>
        /// Deletes the calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to delete.</param>
        void DeleteEvent(ICalendarEvent calendarEvent);

        /// <summary>
        /// Retrieves all of the events within a calendar.
        /// </summary>
        /// <param name="fromDate">The from date to retrieve the events from.</param>
        /// <param name="toDate">The to date to retrieve the events to.</param>
        /// <param name="isNatoStaff">Whether the user is NATO staff.</param>
        /// <returns>All of the <see cref="ICalendarEvent"/> entities within a calendar.</returns>
        IEnumerable<ICalendarEvent> GetEvents(DateTime fromDate, DateTime toDate, bool isNatoStaff);

        /// <summary>
        /// Retrieve the event via its <see cref="ICalendarEvent.Id"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="ICalendarEvent.Id"/>.</param>
        /// <param name="isNatoStaff">Whether the user is NATO staff.</param>
        /// <returns>
        /// The <see cref="ICalendarEvent"/>, retrieved via its <see cref="ICalendarEvent.Id"/> property.
        /// </returns>
        ICalendarEvent GetEvent(int id, bool isNatoStaff);
    }
}
