using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Voting
{
    /// <summary>
    /// Service for working with <see cref="RevisionVotingPeriodLink"/> entities.
    /// </summary>
    public class RevisionVotingPeriodLinkService : BaseDbEntityService<RevisionVotingPeriodLink>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodLinkService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public RevisionVotingPeriodLinkService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="RevisionVotingPeriodLink"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="entity">The <see cref="RevisionVotingPeriodLink"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(RevisionVotingPeriodLink entity, Dictionary<string, string> modelErrors)
        {
            // Ensure End date is not before the start date.
            if (entity.End < entity.Start)
            {
                modelErrors.Add(nameof(entity.End), $"{nameof(entity.End)} cannot be before {nameof(entity.Start)}.");
            }

            // Ensure End date is not after the end date of the voting period.
            if (entity.End > entity.VotingPeriod.PeriodEnd)
            {
                modelErrors.Add(
                    nameof(entity.End),
                    $"{nameof(entity.End)} cannot be after the associated {nameof(VotingPeriod)}'s " +
                    $"{nameof(VotingPeriod.PeriodEnd)} date.");
            }
        }
    }
}
