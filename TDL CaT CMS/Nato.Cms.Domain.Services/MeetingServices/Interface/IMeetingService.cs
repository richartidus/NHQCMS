using Nato.Cms.Domain.Models;
using System.Collections.Generic;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.Interface
{
    /// <summary>
    /// Interface for services that interact with <see cref="Meeting"/> entities.
    /// </summary>
    public interface IMeetingService : IBaseDbEntityService<Meeting>
    {

        /// <summary>
        /// Method for getting all <see cref="Meeting"/>s where <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> attending <see cref="Meeting"/>s.</param>
        /// <returns>All <see cref="Meeting"/>s where <see cref="User"/> in on the list of <see cref="Meeting.Attendees"/>.</returns>
        IEnumerable<Meeting> GetActiveMeetingsWhereUserIsAttendee(User user);
    }
}
