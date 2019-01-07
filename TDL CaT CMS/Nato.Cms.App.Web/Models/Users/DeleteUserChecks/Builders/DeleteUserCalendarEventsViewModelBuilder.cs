using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.
    /// </summary>
    public class DeleteUserCalendarEventsViewModelBuilder : IDeleteUserCalendarEventsViewModelBuilder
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
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="calendarService">Service to interact with <see cref="ICalendarEvent"/> entities.</param>
        public DeleteUserCalendarEventsViewModelBuilder(
            ICalendarService calendarService)
        {
            _calendarService = calendarService
                ?? throw new ArgumentNullException(nameof(calendarService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user"> The <see cref="User"/> to build the <see cref="DeleteUserCalendarEventsViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserCalendarEventsViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserCalendarEventsViewModel"/>.</returns>
        public DeleteUserCalendarEventsViewModel Build()
        {
            Validate();
            var viewModel = new DeleteUserCalendarEventsViewModel()
            {
                UserId = _user.Id,
                CalendarEvents = _calendarService.GetCalendarEventsForAuthor(_user, DateTime.Today, DateTime.MaxValue)
                .Select(calendarEvent => new DeleteUserCalendarEventsItemViewModel(calendarEvent))
            };

            return viewModel;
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