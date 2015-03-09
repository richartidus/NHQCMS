using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality that a meeting repository requires
    /// </summary>
    public interface IMeetingRepository:IBasicRepository<Meeting,int>
    {
        /// <summary>
        /// Returns the meetings for a given group
        /// </summary>
        /// <param name="group">Group to retrieve meetings for</param>
        /// <returns>Meetings for group</returns>
        IEnumerable<Meeting> Get(Group group);

        /// <summary>
        /// Gets the current meeting for the passed group.
        /// </summary>
        /// <param name="group">The group to get the meeting for.</param>
        /// <returns>The current meeting for the group if there is one, null otherwise.</returns>
        Meeting GetCurrentMeetingForGroup(Group group);
    }
}
