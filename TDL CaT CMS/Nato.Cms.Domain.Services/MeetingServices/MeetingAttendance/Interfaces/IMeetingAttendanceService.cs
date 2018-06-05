using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces
{
    /// <summary>
    /// Service for interacting with the attendance of a <see cref="Meeting"/>.
    /// </summary>
    public interface IMeetingAttendanceService
    {
        /// <summary>
        /// Process a request to change the <see cref="MeetingAttendanceStatus"/> for a <see cref="MeetingAttendee"/>,
        /// for a specific <see cref="Meeting"/>.
        /// </summary>
        /// <param name="attendee"><see cref="MeetingAttendee"/> that is changing their attendance status.</param>
        /// <param name="meeting">The <see cref="Meeting"> to change <see cref="MeetingAttendanceStatus"/> for.</see></param>
        /// <param name="status">Status that the <see cref="MeetingAttendee"/> is changing to.</param>
        void ChangeAttendanceStatus(MeetingAttendee attendee, Meeting meeting, MeetingAttendanceStatus status);

        /// <summary>
        /// Retrieves the <see cref="MeetingAttendanceStatus"/> for a specific <see cref="MeetingAttendee"/>
        /// and <see cref="Meeting"/>.
        /// </summary>
        /// <param name="attendee"><see cref="MeetingAttendee"/> requesting their <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve <see cref="MeetingAttendanceStatus"/> for.</param>
        /// <returns>Status of the <see cref="MeetingAttendee"/>'s attendance at a <see cref="Meeting"/>.</returns>
        MeetingAttendanceStatus GetAttendanceStatus(MeetingAttendee attendee, Meeting meeting);

        /// <summary>
        /// Retrieves the <see cref="MeetingAttendee"/> entities that are attending a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to retrieve the attendees for.</param>
        /// <returns>User entities that are attending a <see cref="Meeting"/>.</returns>
        IEnumerable<MeetingAttendee> GetAttendees(Meeting meeting);

        /// <summary>
        /// Checks if a duplicate <see cref="MeetingAttendee"/> already exists in the database.
        /// </summary>
        /// <param name="attendee">The attendee to check against.</param>
        /// <returns>
        /// { 0} - No attendees found,
        /// {!0} - Attendee found, returns Id.
        /// </returns>
        int GetImplementationId(MeetingAttendee attendee);
    }
}
