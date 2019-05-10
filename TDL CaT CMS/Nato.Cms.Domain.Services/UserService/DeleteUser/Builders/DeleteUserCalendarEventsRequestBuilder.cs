using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserCalendarEventsRequest"/>.
    /// </summary>
    public class DeleteUserCalendarEventsRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="ICalendarEvent"/> entities.
        /// </summary>
        private readonly ICalendarService _calendarService;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsRequestBuilder"/> class.
        /// </summary>
        /// <param name="calendarService">Service to interact with <see cref="ICalendarEvent"/> entities.</param>
        public DeleteUserCalendarEventsRequestBuilder(
            ICalendarService calendarService)
        {
            _calendarService = calendarService
                ?? throw new ArgumentNullException(nameof(calendarService), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.CalendarEvents;

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user"> The <see cref="User"/> to build the <see cref="DeleteUserCalendarEventsRequest"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCalendarEventsRequest"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserCalendarEventsRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            return new DeleteUserCalendarEventsRequest()
            {
                UserId = _user.Id,
                CalendarEvents = _calendarService
                    .GetCalendarEventsForAuthor(_user, DateTime.Today, DateTime.MaxValue)
                    .Select(calendarEvent => new DeleteUserCalendarEventItemRequest()
                    {
                        EventId = calendarEvent.Id,
                        EventTitle = calendarEvent.Title,
                        EventStartDate = calendarEvent.StartTime,
                        EventEndDate = calendarEvent.EndTime,
                        EventType = calendarEvent.EventType.ToString(),
                        EventAuthor = calendarEvent.Author,
                        IsAllDay = calendarEvent.IsAllDay,
                    })
            };
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        public void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}
