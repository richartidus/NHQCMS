using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Service for interacting with <see cref="MeetingAttendee"/> entities.
    /// </summary>
    public class MeetingAttendeeService : BaseDbEntityService<MeetingAttendee>, IMeetingAttendeeService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for interacting with database entities.</param>
        public MeetingAttendeeService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes a <see cref="MeetingAttendee"/> by the given <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="MeetingAttendee"/> to delete.</param>
        public void Delete(int id)
        {
            Repository.Delete(id);
        }

        /// <summary>
        /// Deletes a <see cref="MeetingAttendee"/> by the given <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="attendee">The <see cref="MeetingAttendee"/> to delete.</param>
        public void Delete(MeetingAttendee attendee)
        {
            Repository.Delete(attendee.Id);
        }
    }
}
