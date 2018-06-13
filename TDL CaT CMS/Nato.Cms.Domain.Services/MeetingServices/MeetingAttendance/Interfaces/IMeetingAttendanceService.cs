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
    }
}
