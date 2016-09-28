using System.Collections.Generic;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository{TEntity}"/> of type <see cref="RevisionVotingPeriodLink"/>.
    /// </summary>
    public static class RevisionVotingPeriodLinkRepository
    {
        /// <summary>
        /// Saves an enumerable of <see cref="RevisionVotingPeriodLink"/>.
        /// </summary>
        /// <param name="repository">Repository being extended.</param>
        /// <param name="revisionVotingPeriodLinks">Enumerable to save.</param>
        public static void Save(
            this GenericRepository<RevisionVotingPeriodLink> repository,
            IEnumerable<RevisionVotingPeriodLink> revisionVotingPeriodLinks)
        {
            foreach (var revisionVotingPeriodLink in revisionVotingPeriodLinks)
            {
                repository.Save(revisionVotingPeriodLink);
            }
        }
    }
}
