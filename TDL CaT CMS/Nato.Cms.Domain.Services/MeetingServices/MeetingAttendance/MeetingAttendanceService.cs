using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Exceptions;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Service for interaction with attendance of a <see cref="User"/> for a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingAttendanceService : IMeetingAttendanceService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// Service for interacting with <see cref="MeetingAttendee"/> entities.
        /// </summary>
        private IMeetingAttendeeService _meetingAttendeeService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public MeetingAttendanceService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfwork = unitOfWork;
            _meetingAttendeeService = new MeetingAttendeeService(unitOfWork);
        }

        /// <summary>
        /// Process a request to change the <see cref="MeetingAttendanceStatus"/> for a <see cref="MeetingAttendee"/>,
        /// for a specific <see cref="Meeting"/>.
        /// </summary>
        /// <param name="attendee"><see cref="MeetingAttendee"/> that is changing their attendance status.</param>
        /// <param name="meeting">The <see cref="Meeting"> to change <see cref="MeetingAttendanceStatus"/> for.</see></param>
        /// <param name="status">Status that the <see cref="MeetingAttendee"/> is changing to.</param>
        public void ChangeAttendanceStatus(MeetingAttendee attendee, Meeting meeting, MeetingAttendanceStatus status)
        {
            ValidateUserIsInGroup(attendee, meeting.Group);
            int meetingAttendeeId = GetImplementationId(attendee);
            attendee.Id = meetingAttendeeId;
            if (status == MeetingAttendanceStatus.Going && meeting.Attendees.Contains(attendee) == false)
            {
                if (meetingAttendeeId != 0)
                {
                    attendee.Id = meetingAttendeeId;
                    meeting.Attendees.Add(attendee);
                }
                else
                {
                    meeting.Attendees.Add(attendee);
                }
            }
            else if (status == MeetingAttendanceStatus.NotGoing && meeting.Attendees.Contains(attendee))
            {
                if (meetingAttendeeId != 0)
                {
                    _meetingAttendeeService.Delete(meetingAttendeeId);
                }

                meeting.Attendees.Remove(attendee);
            }

            _unitOfwork.GetRepository<Meeting>().Save(meeting);
        }

        /// <summary>
        /// Checks if a duplicate <see cref="MeetingAttendee"/> already exists in the database.
        /// </summary>
        /// <param name="attendee">The attendee to check against.</param>
        /// <returns>
        /// { 0} - No attendees found,
        /// {!0} - Attendee found, returns Id.
        /// </returns>
        public int GetImplementationId(MeetingAttendee attendee)
        {
            int returnValue = 0;
            var allAttendees = _unitOfwork.GetRepository<MeetingAttendee>().UnderlyingDbSet();
            var selectedAttendees = allAttendees
                .Where(a => a.Meeting.Id == attendee.Meeting.Id && a.User.Id == attendee.User.Id)
                .Select(a => a.Id)
                .ToList();
            if (selectedAttendees.Count() == 1)
            {
                returnValue = selectedAttendees.First();
                _meetingAttendeeService.Delete(returnValue);
            }
            else if (selectedAttendees.Count() > 1)
            {
                returnValue = selectedAttendees.First();
                for (int i = 0; i < selectedAttendees.Count(); i++)
                {
                    _meetingAttendeeService.Delete(selectedAttendees.ElementAt(i));
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Retrieves the <see cref="MeetingAttendanceStatus"/> for a specific <see cref="MeetingAttendee"/>
        /// and <see cref="Meeting"/>.
        /// </summary>
        /// <param name="attendee"><see cref="MeetingAttendee"/> requesting their <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <returns>Status of the <see cref="MeetingAttendee"/>'s attendance at a <see cref="Meeting"/>.</returns>
        public MeetingAttendanceStatus GetAttendanceStatus(MeetingAttendee attendee, Meeting meeting)
        {
            var attendanceStatus = MeetingAttendanceStatus.NotGoing;
            if (meeting.Attendees.Contains(attendee))
            {
                attendanceStatus = MeetingAttendanceStatus.Going;
            }

            return attendanceStatus;
        }

        /// <summary>
        /// Retrieve the attendees for a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve attendees for. </param>
        /// <returns>The attendees for a <see cref="Meeting"/>.</returns>
        public IEnumerable<MeetingAttendee> GetAttendees(Meeting meeting)
        {
            return meeting.Attendees;
        }

        /// <summary>
        /// Validates that the <see cref="MeetingAttendee"/> is in the <see cref="Group"/>.
        /// </summary>
        /// <param name="attendee"><see cref="MeetingAttendee"/> to validate.</param>
        /// <param name="group"><see cref="Group"/> to validate.</param>
        private void ValidateUserIsInGroup(MeetingAttendee attendee, Group group)
        {
            if (group.IsActive(attendee.User) == false)
            {
                throw new UserCannotAttendMeetingException(
                    $@"User '{attendee.User.FullName}' with an ID of '{attendee.User.Id}' does not have an account with group
                    '{group.FullName}' with an ID of '{group.Id}'");
            }
        }
    }
}
