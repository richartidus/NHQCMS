using System;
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
        /// Retrieve the <see cref="BaseCalendarEvent"/> events for a <see cref="User"/>.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="BaseCalendarEvent"/> for.</param>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <returns>Calendar Events for the provided <see cref="User"/>.</returns>
        IEnumerable<ICalendarEvent> GetCalendarEvents(User user, DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Retrieve the <see cref="BaseCalendarEvent"/> events that the <see cref="User"/> is the author of.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="BaseCalendarEvent"/> for.</param>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <returns>Calendar Events that the <see cref="User"/> is the author of.</returns>
        IEnumerable<ICalendarEvent> GetCalendarEventsForAuthor(User user, DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Retrieves the <see cref="ICalendarEvent"/>, using the provided event and type.
        /// </summary>
        /// <param name="eventId">Id of the <see cref="ICalendarEvent"/>.</param>
        /// <param name="eventScope">Event Scope of the <see cref="ICalendarEvent"/>.</param>
        /// <param name="user">The user attempting to retrieve the event.</param>
        /// <returns>Retrieved calendar event.</returns>
        ICalendarEvent GetCalendarEvent(int eventId, CalendarEventScope eventScope, User user);

        /// <summary>
        /// Creates the calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to create.</param>
        void CreateCalendarEvent(ICalendarEvent calendarEvent);

        /// <summary>
        /// Updates a calendar event.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to update.</param>
        /// <param name="user">The user updating the calendar event.</param>
        void UpdateCalendarEvent(ICalendarEvent calendarEvent, User user);

        /// <summary>
        /// Deletes the provided <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">Calendar Event to delete.</param>
        /// <param name="user">User performing the delete action.</param>
        void DeleteCalendarEvent(ICalendarEvent calendarEvent, User user);
    }
}
