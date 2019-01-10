using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Service for interacting with <see cref="Meeting"/> entities.
    /// </summary>
    public class MeetingService : BaseDbEntityService<Meeting>, IMeetingService
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        private readonly IMeetingAttendeeService _meetingAttendeeService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interacting with the database.</param>
        /// <param name="meetingAttendeeService">Service for interaction with <see cref="Meeting.Attendees"/> entities.</param>
        public MeetingService(
            UnitOfWork unitOfWork,
            IMeetingAttendeeService meetingAttendeeService)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
            _meetingAttendeeService = meetingAttendeeService
                ?? throw new ArgumentNullException(nameof(meetingAttendeeService), "Cannot be null");
        }

        /// <summary>
        /// Method for getting all <see cref="Meeting"/>s where <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> attending <see cref="Meeting"/>s.</param>
        /// <returns>All <see cref="Meeting"/>s where <see cref="User"/> in on the list of <see cref="Meeting.Attendees"/>.</returns>
        public IEnumerable<Meeting> GetActiveMeetingsWhereUserIsAttendee(User user)
        {
            var meetings = GetAll()
            .Where(meeting => meeting.Status != MeetingStatus.Closed)
            .ToList();
            var meetingsUserIsNotAttending = new List<Meeting>();
            foreach (var meeting in meetings)
            {
                if (_meetingAttendeeService.GetAttendanceStatus(user, meeting) == MeetingAttendanceStatus.NotGoing)
                {
                    meetingsUserIsNotAttending.Add(meeting);
                }
            }

            meetings.RemoveAll(meeting => meetingsUserIsNotAttending.Contains(meeting));

            return meetings;
        }
    }
}