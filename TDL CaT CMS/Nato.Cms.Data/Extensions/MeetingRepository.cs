using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions to generic repository of type <see cref="Meeting"/>
    /// </summary>
    public static class MeetingRepository
    {
        /// <summary>
        /// Get all the Meetings for the specified Group.
        /// Used for both the <see cref="Get"/> and <see cref="GetCurrentMeeting"/> actions.
        /// </summary>
        /// <returns>List of Meetings for a Group.</returns>
        private static IEnumerable<Meeting> GetMeetingsForGroup(GenericRepository<Meeting> repository, Group group)
        {
            return repository.Get(meeting => meeting.Group.Id == group.Id);     
        }

        /// <summary>
        /// Get all the Meetings for the specified Group.
        /// </summary>
        /// <returns>All Meetings for the specified Group.</returns>
        public static IEnumerable<Meeting> Get(this GenericRepository<Meeting> repository, Group group)
        {
            return GetMeetingsForGroup(repository, group);
        }

        /// <summary>
        /// Get the current Open <see cref="MeetingStatus"/> Meeting for a Group.
        /// </summary>
        /// <returns>The current Meeting for a Group.</returns>
        public static Meeting GetCurrentMeeting(this GenericRepository<Meeting> repository, Group group)
        {
            return GetMeetingsForGroup(repository, group)
                .Where(m => m.Status == MeetingStatus.Open)
                .FirstOrDefault();
        }
    }
}
