using System.Collections.Generic;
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
        /// Service for interacting with <see cref="MeetingAttendee"/> entities.
        /// </summary>
        private IMeetingAttendeeService _meetingAttendeeService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public MeetingAttendanceService(UnitOfWork unitOfWork)
        {
            _meetingAttendeeService = new MeetingAttendeeService(unitOfWork, new MeetingService(unitOfWork));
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
