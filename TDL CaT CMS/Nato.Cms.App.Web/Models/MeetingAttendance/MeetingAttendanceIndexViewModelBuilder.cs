using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// Builder for constructing a <see cref="MeetingAttendanceIndexViewModel"/>.
    /// </summary>
    public class MeetingAttendanceIndexViewModelBuilder
    {
        /// <summary>
        /// Service for interacting with a <see cref="Meeting"/>s attendees.
        /// </summary>
        private readonly IMeetingAttendanceService _meetingAttendanceService;

        /// <summary>
        /// Meeting to construct the view model from.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// User to construct the view model from.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceIndexViewModelBuilder"/> class.
        /// </summary>
        /// <param name="meetingAttendanceService">Service for interacting with a <see cref="Meeting"/>s attendees.</param>
        public MeetingAttendanceIndexViewModelBuilder(IMeetingAttendanceService meetingAttendanceService)
        {
            if (meetingAttendanceService == null)
            {
                throw new ArgumentNullException(nameof(meetingAttendanceService), "Meeting Attendance Service cannot be null.");
            }

            _meetingAttendanceService = meetingAttendanceService;
        }

        /// <summary>
        /// Set the <see cref="Meeting"/> that the view model will be constructed from.
        /// </summary>
        /// <param name="meeting">Meeting that the view model will be constructed from.</param>
        /// <returns>Builder with the <see cref="Meeting"/> set.</returns>
        public MeetingAttendanceIndexViewModelBuilder WithMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Set the <see cref="User"/> that the view model will be constructed from.
        /// </summary>
        /// <param name="user">User that the view model will be constructed from.</param>
        /// <returns>Buidler with <see cref="User"/> set.</returns>
        public MeetingAttendanceIndexViewModelBuilder WithUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Construct the <see cref="MeetingAttendanceIndexViewModel"/> from the parameters set.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public MeetingAttendanceIndexViewModel Build()
        {
            Validate();

            return _meeting != null
                ? new MeetingAttendanceIndexViewModel(_meeting, _meetingAttendanceService.GetAttendanceStatus(_user, _meeting))
                : new MeetingAttendanceIndexViewModel();
        }

        /// <summary>
        /// Ensures that the builder is in a state to build.
        /// </summary>
        private void Validate()
        {
            if (_meeting != null && _user == null)
            {
                throw new BuilderException("User cannot be null if a Meeting is specified.", nameof(User));
            }
        }
    }
}