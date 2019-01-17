using System;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
    /// </summary>
    public class DeleteUserChecksViewModelBuilder : IDeleteUserChecksViewModelBuilder
    {
        /// <summary>
        /// Builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        private readonly IDeleteUserCalendarEventsViewModelBuilder _calendarEventsViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeViewModelBuilder _meetingAttendeeViewModelBuilder;

        /// <summary>
        /// The <see cref="DeleteUserMeetingAttendeeRequest"/> for the <see cref="Meeting"/> attendee panel.
        /// </summary>
        private DeleteUserMeetingAttendeeRequest _meetingAttendeeDomainModel;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModelBuilder"/> class.
        /// </summary>
        /// <param name="calendarEventsViewModelBuilder"><see cref="DeleteUserCalendarEventsViewModelBuilder"/> for building a <see cref="DeleteUserCalendarEventsViewModel"/>.</param>
        /// <param name="meetingAttendeeViewModelBuilder"><see cref="DeleteUserMeetingAttendeeViewModelBuilder"/> for building a <see cref="DeleteUserMeetingAttendeeViewModelBuilder"/>.</param>
        public DeleteUserChecksViewModelBuilder(
            IDeleteUserCalendarEventsViewModelBuilder calendarEventsViewModelBuilder,
            IDeleteUserMeetingAttendeeViewModelBuilder meetingAttendeeViewModelBuilder)
        {
            _calendarEventsViewModelBuilder = calendarEventsViewModelBuilder
                ?? throw new ArgumentNullException(nameof(calendarEventsViewModelBuilder), "Cannot be null");
            _meetingAttendeeViewModelBuilder = meetingAttendeeViewModelBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserChecksViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> wtih.
        /// </summary>
        /// <param name="meetingAttendeeDomainModel">The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserChecksViewModelBuilder SetMeetingAttendeeDomainModel(DeleteUserMeetingAttendeeRequest meetingAttendeeDomainModel)
        {
            _meetingAttendeeDomainModel = meetingAttendeeDomainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        public DeleteUserChecksViewModel Build()
        {
            Validate();

            return new DeleteUserChecksViewModel()
            {
                UserId = _user.Id,
                CalendarEventsViewModel = BuildCalendarEventsViewModel(),
                MeetingAttendeeViewModel = BuildMeetingAttendeeViewModel()
            };
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserCalendarEventsViewModel"/>.</returns>
        private DeleteUserCalendarEventsViewModel BuildCalendarEventsViewModel()
        {
            return _calendarEventsViewModelBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeViewModel"/>.</returns>
        private DeleteUserMeetingAttendeeViewModel BuildMeetingAttendeeViewModel()
        {
            var returnResult = default(DeleteUserMeetingAttendeeViewModel);
            if (_meetingAttendeeDomainModel == null)
            {
                returnResult = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                returnResult = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_meetingAttendeeDomainModel)
                    .Build();
            }

            return returnResult;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}