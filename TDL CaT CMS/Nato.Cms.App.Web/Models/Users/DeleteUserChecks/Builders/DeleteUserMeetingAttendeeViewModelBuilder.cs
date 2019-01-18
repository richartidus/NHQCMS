using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
    /// </summary>
    public class DeleteUserMeetingAttendeeViewModelBuilder : IDeleteUserMeetingAttendeeViewModelBuilder
    {
        /// <summary>
        /// Service for deleting <see cref="User"/>(s).
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private DeleteUserMeetingAttendeeRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserMeetingAttendeeViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserService">Service to deleting the <see cref="User"/>.</param>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> instances.</param>
        public DeleteUserMeetingAttendeeViewModelBuilder(
            IDeleteUserService deleteUserService,
            IMeetingService meetingService)
        {
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserMeetingAttendeeViewModelBuilder SetDomainModel(
            DeleteUserMeetingAttendeeRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserMeetingAttendeeViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserMeetingAttendeeViewModel"/>.</returns>
        public DeleteUserMeetingAttendeeViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserMeetingAttendeeViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserMeetingAttendeeViewModel()
                {
                    UserId = _user.Id,
                    Meetings = _meetingService.GetActiveMeetingsWhereUserIsAttendee(_user)
                    .Select(meeting => new DeleteUserMeetingAttendeeItemViewModel(meeting))
                };
            }
            else
            {
                viewModel = new DeleteUserMeetingAttendeeViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Method for ensuring the builder is in the correct state to build.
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