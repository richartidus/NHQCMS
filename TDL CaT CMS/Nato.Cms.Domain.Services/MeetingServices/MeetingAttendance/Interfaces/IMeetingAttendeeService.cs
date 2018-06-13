using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="MeetingAttendee"/> entities.
    /// </summary>
    public interface IMeetingAttendeeService : IBaseDbEntityService<MeetingAttendee>
    {
        /// <summary>
        /// Deletes a <see cref="MeetingAttendee"/> by the given Id.
        /// </summary>
        /// <param name="id">The Id of the <see cref="MeetingAttendee"/> to delete.</param>
        void Delete(int id);

        /// <summary>
        /// Deletes a <see cref="MeetingAttendee"/> by the given Id.
        /// </summary>
        /// <param name="attendee">The <see cref="MeetingAttendee"/> to delete.</param>
        void Delete(MeetingAttendee attendee);

        /// <summary>
        /// Sets the attendance status to Attending.
        /// </summary>
        /// <param name="attendee">The attendee's status to change.</param>
        void SetAttending(MeetingAttendee attendee);

        /// <summary>
        /// Sets the attendance status to Not Attending.
        /// </summary>
        /// <param name="attendee">The attendee's status to change.</param>
        void SetNotAttending(MeetingAttendee attendee);

        /// <summary>
        /// Checks and returns a users attendance status.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <param name="meeting">The meeting in the context of the user's attendance.</param>
        /// <returns>A <see cref="MeetingAttendanceStatus"/>.</returns>
        MeetingAttendanceStatus GetAttendanceStatus(User user, Meeting meeting);

        /// <summary>
        /// Gets and returns a <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="user">The user to get the <see cref="MeetingAttendee"/> implementation for.</param>
        /// <param name="meeting">The meeting in context of the <see cref="MeetingAttendee"/>.</param>
        /// <returns>A <see cref="MeetingAttendee"/>.</returns>
        MeetingAttendee GetAttendee(User user, Meeting meeting);
    }
}
