using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Class for interacting with <see cref="VotingPeriod"/> entities.
    /// </summary>
    public class VotingPeriodService : BaseDbEntityService<VotingPeriod>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public VotingPeriodService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Retrieve the votable <see cref="Revision"/> entities for a <see cref="VotingPeriod"/>.
        /// </summary>
        /// <param name="votingPeriod"><see cref="VotingPeriod"/> to retrieve votable <see cref="Revision"/> entities for.</param>
        /// <returns>The votable <see cref="Revision"/> entities for a <see cref="VotingPeriod"/>.</returns>
        public IEnumerable<Revision> GetVotableRevisions(VotingPeriod votingPeriod)
        {
            if (votingPeriod == null)
            {
                throw new ArgumentNullException(nameof(votingPeriod), "Voting Period cannot be null.");
            }

            var revisionsInVotingPeriod = votingPeriod.GetRevisionsInPeriod();

            var votableRevisions = UnitOfWork.GetRepository<ChangeProposal>()
                .Get()
                .Where(changeProposal => changeProposal.SubmittedTo().Id == votingPeriod.Meeting.Group.Id &&
                        changeProposal.CurrentSection() != null &&
                        changeProposal.CurrentSection().VoteFrom)
                .Select(changeProposal => changeProposal.GetLatestPublishedRevision())
                .Where(revision =>
                    revision != null &&
                    revisionsInVotingPeriod.Contains(revision) == false);

            return votableRevisions;
        }

        /// <summary>
        /// Retrieve the current <see cref="VotingPeriod"/> for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to retrieve active <see cref="VotingPeriod"/> for.</param>
        /// <returns>Retrieve the current <see cref="VotingPeriod"/> for a group. </returns>
        public VotingPeriod GetActiveVotingPeriodForGroup(Group group)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group), "Group cannot be null.");
            }

            return Repository
                .Get()
                .FirstOrDefault(votingPeriod => votingPeriod.Meeting.Group.Equals(group) && votingPeriod.Active);
        }
    }
}
