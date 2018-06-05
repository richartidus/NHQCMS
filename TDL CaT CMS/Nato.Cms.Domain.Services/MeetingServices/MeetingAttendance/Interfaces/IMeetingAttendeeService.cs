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
    }
}
