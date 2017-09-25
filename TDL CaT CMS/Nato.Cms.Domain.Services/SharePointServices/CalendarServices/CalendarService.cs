using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Service for interaction with Calendar.
    /// </summary>
    public class CalendarService : ICalendarService
    {
        /// <summary>
        /// Handler for interacting with calendar storage.
        /// </summary>
        private readonly ICalendarHandler _calendarHandler;

        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarService"/> class.
        /// </summary>
        /// <param name="calendarHandler">The handler for interacting with calendar storage.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public CalendarService(ICalendarHandler calendarHandler, UnitOfWork unitOfWork)
        {
            if (calendarHandler == null)
            {
                throw new ArgumentNullException(nameof(calendarHandler), "Calendar Handler cannot be null.");
            }

            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"{nameof(unitOfWork)} cannot be null.");
            }

            _calendarHandler = calendarHandler;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieve the <see cref="BaseCalendarEvent"/> events for a <see cref="User"/>.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="BaseCalendarEvent"/> for.</param>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <returns>Calendar Events for the provided <see cref="User"/>.</returns>
        public IEnumerable<ICalendarEvent> GetCalendarEvents(User user, DateTime fromDate, DateTime toDate)
        {
            var events = GetMeetingEvents(fromDate, toDate).ToList();
            var sharePointEvents = GetCalendarHandlerEvents(user, fromDate, toDate);
            events.AddRange(sharePointEvents);

            return events;
        }

        /// <summary>
        /// Retrieve the <see cref="ICalendarEvent"/> from it's <see cref="ICalendarEvent.Id"/> property.
        /// </summary>
        /// <param name="eventId">Id of the event to retrieve.</param>
        /// <param name="eventScope">Scope of the event to retrieve.</param>
        /// <param name="user">User to retrieve event for.</param>
        /// <returns>The requested <see cref="ICalendarEvent"/>.</returns>
        /// <exception cref="CalendarEventNotFoundException">Thrown if the event could not be found.</exception>
        public ICalendarEvent GetCalendarEvent(int eventId, CalendarEventScope eventScope, User user)
        {
            var calendarEvent = default(ICalendarEvent);

            // Figure out if it is a Meeting event or a Calendar event, via its scope.
            if (eventScope == CalendarEventScope.Calendar)
            {
                if (user.IsNato() == false)
                {
                    throw new CalendarAccessDeniedException("User is not of a NATO status.");
                }

                calendarEvent = _calendarHandler.GetEvent(eventId);
            }
            else
            {
                calendarEvent = GetMeetingEvent(eventId, user);
            }

            return calendarEvent;
        }

        /// <summary>
        /// Create a calendar event, using the data structure provided.
        /// </summary>
        /// <param name="calendarEvent">Calendar event structure.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model provided is invalid.</exception>
        public void CreateCalendarEvent(ICalendarEvent calendarEvent)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            ValidateCalendarEvent(calendarEvent);

            _calendarHandler.CreateEvent(calendarEvent);
        }

        /// <summary>
        /// Update a calendar event, using the data structure provided.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to update.</param>
        /// <param name="user">User that is updating the event.</param>
        public void UpdateCalendarEvent(ICalendarEvent calendarEvent, User user)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            if (calendarEvent.EventScope == CalendarEventScope.Meeting)
            {
                throw new CalendarAccessDeniedException("Cannot update a meeting event.");
            }

            // Ensure that the event exists, and that the user can edit it.
            var calendarEventToUpdate = _calendarHandler.GetEvent(calendarEvent.Id);
            if (calendarEventToUpdate.UserCanModify(user) == false)
            {
                throw new CalendarAccessDeniedException("User cannot edit event.");
            }

            ValidateCalendarEvent(calendarEvent);

            _calendarHandler.UpdateEvent(calendarEvent);
        }

        /// <summary>
        /// Deletes the provided <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">Calendar Event to delete.</param>
        /// <param name="user">User performing the delete action.</param>
        public void DeleteCalendarEvent(ICalendarEvent calendarEvent, User user)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }

            if (calendarEvent.UserCanModify(user) == false)
            {
                throw new CalendarAccessDeniedException("User cannot delete event.");
            }

            if (calendarEvent.EventScope == CalendarEventScope.Meeting)
            {
                throw new CalendarAccessDeniedException("Cannot delete a meeting event.");
            }

            _calendarHandler.DeleteEvent(calendarEvent);
        }

        /// <summary>
        /// Retrieve the <see cref="ICalendarEvent"/> entities for a <see cref="User"/>.
        /// </summary>
        /// <param name="user">The user to retrieve the events for.</param>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <returns>The <see cref="ICalendarEvent"/> entities for a <see cref="User"/>.</returns>
        /// <remarks>If the <see cref="User"/> is not a NATO user, no events are returned.</remarks>
        private IEnumerable<ICalendarEvent> GetCalendarHandlerEvents(User user, DateTime fromDate, DateTime toDate)
        {
            var events = new List<ICalendarEvent>();
            if (user.IsNato())
            {
                events.AddRange(_calendarHandler.GetEvents(fromDate, toDate));
            }

            return events;
        }

        /// <summary>
        /// Retrieve an individual <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="ICalendarEvent"/> to retrieve with.</param>
        /// <param name="user"><see cref="User"/> that is retrieving the event.</param>
        /// <returns><see cref="ICalendarEvent"/>, retrieved via its Id.</returns>
        private ICalendarEvent GetMeetingEvent(int id, User user)
        {
            var groupsToSearch = user.GetActiveGroups();
            var meeting = groupsToSearch.SelectMany(group => group.Meetings)
                .FirstOrDefault(meetingSearched => meetingSearched.Id == id);

            if (meeting == null)
            {
                throw new CalendarEventNotFoundException("Calendar Event not found.");
            }

            return new MeetingCalendarEvent(meeting);
        }

        /// <summary>
        /// Retrieve the <see cref="Meeting"/> events for a specific timeframe.
        /// </summary>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <returns>Meeting Calendar Events for the timeframe.</returns>
        private IEnumerable<ICalendarEvent> GetMeetingEvents(DateTime fromDate, DateTime toDate)
        {
            var meetings = _unitOfWork
                .GetRepository<Meeting>()
                .UnderlyingDbSet()
                .Where(meeting => meeting.Start >= fromDate)
                .ToList()
                .Where(meeting => meeting.End <= toDate)
                .Select(meeting => new MeetingCalendarEvent(meeting));

            return meetings;
        }

        /// <summary>
        /// Validate that the provided event is in a valid state.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to validate.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model provided is invalid.</exception>
        private void ValidateCalendarEvent(ICalendarEvent calendarEvent)
        {
            var modelErrors = new Dictionary<string, string>();

            ValidateEventTime(calendarEvent, modelErrors);
            ValidateScope(calendarEvent, modelErrors);

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validates the <see cref="ICalendarEvent.EventType"/> to ensure it is a NATO permitted event type.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to validate.</param>
        /// <param name="modelErrors">Thrown if the model provided is invalid.</param>
        private void ValidateScope(ICalendarEvent calendarEvent, Dictionary<string, string> modelErrors)
        {
            if (calendarEvent.EventScope == CalendarEventScope.Meeting)
            {
                modelErrors.Add(nameof(calendarEvent.EventScope), "The Event Type must be of a NATO-permitted event type.");
            }
        }

        /// <summary>
        /// Validate that the <see cref="ICalendarEvent"/> provided has valid <see cref="ICalendarEvent.StartTime"/>
        /// and <see cref="ICalendarEvent.EndTime"/> values.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to validate.</param>
        /// <param name="modelErrors">Model errors to add to.</param>
        private void ValidateEventTime(ICalendarEvent calendarEvent, Dictionary<string, string> modelErrors)
        {
            if (calendarEvent.IsAllDay)
            {
                if (calendarEvent.StartTime.Date > calendarEvent.EndTime.Date)
                {
                    modelErrors.Add(nameof(calendarEvent.StartTime), "Event Start Time cannot be after the End Time for All Day events.");
                }
            }
            else
            {
                if (calendarEvent.StartTime >= calendarEvent.EndTime)
                {
                    modelErrors.Add(nameof(calendarEvent.StartTime), "Event Start Time cannot be at or after the End Time.");
                }
            }
        }
    }
}
