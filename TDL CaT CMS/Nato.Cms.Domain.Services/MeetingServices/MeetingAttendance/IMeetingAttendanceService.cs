using System.Collections;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Service for interacting with the attendance of a <see cref="Meeting"/>.
    /// </summary>
    public interface IMeetingAttendanceService
    {
        /// <summary>
        /// Process a request to change the <see cref="MeetingAttendanceStatus"/> for a <see cref="User"/>,
        /// for a specific <see cref="Meeting"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> that is changing their attendance status.</param>
        /// <param name="meeting">The <see cref="Meeting"> to change <see cref="MeetingAttendanceStatus"/> for.</see></param>
        /// <param name="status">Status that the <see cref="User"/> is changing to.</param>
        void ChangeAttendanceStatus(User user, Meeting meeting, MeetingAttendanceStatus status);

        /// <summary>
        /// Retrieves the <see cref="MeetingAttendanceStatus"/> for a specific <see cref="User"/>
        /// and <see cref="Meeting"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> requesting their <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <returns>Status of the <see cref="User"/>'s attendance at a <see cref="Meeting"/>.</returns>
        MeetingAttendanceStatus GetAttendanceStatus(User user, Meeting meeting);

        /// <summary>
        /// Retrieves the <see cref="User"/> entities that are attending a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to retrieve the attendees for.</param>
        /// <returns>User entities that are attending a <see cref="Meeting"/>.</returns>
        IEnumerable<User> GetAttendees(Meeting meeting);
    }
}
