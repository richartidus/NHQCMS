using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserMeetingAttendeeRequest"/>.
    /// </summary>
    public class DeleteUserMeetingAttendeeRequestBuilder : IDeleteUserMeetingAttendeeRequestBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeRequestBuilder"/> class.
        /// </summary>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> entites.</param>
        public DeleteUserMeetingAttendeeRequestBuilder(
            IMeetingService meetingService)
        {
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserMeetingAttendeeRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        public DeleteUserMeetingAttendeeRequest Build()
        {
            Validate();
            var meetings = _meetingService.GetActiveMeetingsWhereUserIsAttendee(_user);
            return new DeleteUserMeetingAttendeeRequest()
            {
                ActiveMeetingsUserIsAttending = meetings,
                UserId = _user.Id
            };
        }

        /// <summary>
        /// Method for ensuring the builder is in the valid state to build.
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
