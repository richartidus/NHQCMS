using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Exceptions;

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
        }

        /// <summary>
        /// Process a request to change the <see cref="MeetingAttendanceStatus"/> for a <see cref="User"/>,
        /// for a specific <see cref="Meeting"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> that is changing their attendance status.</param>
        /// <param name="meeting">The <see cref="Meeting"> to change <see cref="MeetingAttendanceStatus"/> for.</see></param>
        /// <param name="status">Status that the <see cref="User"/> is changing to.</param>
        public void ChangeAttendanceStatus(User user, Meeting meeting, MeetingAttendanceStatus status)
        {
            ValidateUserIsInGroup(user, meeting.Group);

            if (status == MeetingAttendanceStatus.Going && meeting.Attendees.Contains(user) == false)
            {
                meeting.Attendees.Add(user);
            }
            else if (status == MeetingAttendanceStatus.NotGoing && meeting.Attendees.Contains(user))
            {
                meeting.Attendees.Remove(user);
            }

            _unitOfwork.GetRepository<Meeting>().Save(meeting);
        }

        /// <summary>
        /// Retrieves the <see cref="MeetingAttendanceStatus"/> for a specific <see cref="User"/>
        /// and <see cref="Meeting"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> requesting their <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <returns>Status of the <see cref="User"/>'s attendance at a <see cref="Meeting"/>.</returns>
        public MeetingAttendanceStatus GetAttendanceStatus(User user, Meeting meeting)
        {
            var attendanceStatus = MeetingAttendanceStatus.NotGoing;
            if (meeting.Attendees.Contains(user))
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
        public IEnumerable<User> GetAttendees(Meeting meeting)
        {
            return meeting.Attendees;
        }

        /// <summary>
        /// Validates that the <see cref="User"/> is in the <see cref="Group"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to validate.</param>
        /// <param name="group"><see cref="Group"/> to validate.</param>
        private void ValidateUserIsInGroup(User user, Group group)
        {
            if (group.IsActive(user) == false)
            {
                throw new UserCannotAttendMeetingException(
                    $@"User '{user.FullName}' with an ID of '{user.Id}' does not have an account with group
                    '{group.FullName}' with an ID of '{group.Id}'");
            }
        }
    }
}
