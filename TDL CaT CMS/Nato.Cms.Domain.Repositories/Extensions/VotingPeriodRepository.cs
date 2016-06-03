using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Contains extension methods for generic repositories of type <see cref="VotingPeriod"/>
    /// </summary>
    public static class VotingPeriodRepository
    {
        /// <summary>
        /// Returns a voting period for a specific <see cref="Meeting"/>.
        /// </summary>
        /// <param name="repository">Repository for the <see cref="VotingPeriod"/> entity.</param>
        /// <param name="meeting"><see cref="Meeting"/> to retrieve the voting period for.</param>
        /// <returns>Voting Period for the meeting provided.</returns>
        public static VotingPeriod GetByMeeting(this GenericRepository<VotingPeriod> repository, Meeting meeting)
        {
            return repository.Get(period => period.Meeting.Id == meeting.Id).FirstOrDefault();
        }
    }
}
