using System;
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
        /// View model being constructed.
        /// </summary>
        private MeetingAttendanceIndexViewModel _viewModel;

        /// <summary>
        /// Meeting to construct the view model from.
        /// </summary>
        private Meeting _meeting;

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
        public MeetingAttendanceIndexViewModelBuilder WithMeeting (Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Construct the <see cref="MeetingAttendanceIndexViewModel"/> from the parameters set.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public MeetingAttendanceIndexViewModel Build()
        {
            return _meeting == null
                ? new MeetingAttendanceIndexViewModel(_meeting)
                : new MeetingAttendanceIndexViewModel();
        }
    }
}