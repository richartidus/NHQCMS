using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Service for interaction with attendance of a <see cref=""/>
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
            throw new NotImplementedException();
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
    }
}
