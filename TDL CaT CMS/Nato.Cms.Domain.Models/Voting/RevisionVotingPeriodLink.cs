using System;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Voting
{
    /// <summary>
    /// Represents the link between a <see cref="Revision"/> and a <see cref="VotingPeriod"/>.
    /// </summary>
    public class RevisionVotingPeriodLink : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="End"/>.
        /// </summary>
        private DateTimeOffset _end;

        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodLink"/> class.
        /// </summary>
        /// <param name="revision">The revision to assign to a <see cref="VotingPeriod"/>.</param>
        /// <param name="votingPeriod">The <see cref="VotingPeriod"/> to assign the <see cref="Revision"/> to.</param>
        /// <param name="startNow">
        /// True to set <see cref="Start"/> to the current date, false to use the end date for the
        /// <see cref="VotingPeriod"/>.
        /// </param>
        public RevisionVotingPeriodLink(Revision revision, VotingPeriod votingPeriod, bool startNow = false)
        {
            if (revision == null)
            {
                throw new ArgumentNullException(nameof(revision));
            }

            if (votingPeriod == null)
            {
                throw new ArgumentNullException(nameof(votingPeriod));
            }

            Revision = revision;
            VotingPeriod = votingPeriod;

            if (startNow)
            {
                Start = DateTime.UtcNow;
            }
            else
            {
                Start = votingPeriod.PeriodStart;
            }

            End = votingPeriod.PeriodEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodLink"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RevisionVotingPeriodLink()
        {
        }

        /// <summary>
        /// Gets the date that voting started for the <see cref="Revision"/>.
        /// </summary>
        public DateTimeOffset Start { get; private set; }

        /// <summary>
        /// Gets or sets the date that voting ends (or ended) on.
        /// </summary>
        public DateTimeOffset End
        {
            get
            {
                return _end;
            }

            set
            {
                if (value < Start)
                {
                    throw new ModelInvalidException(nameof(End), $"{nameof(End)} cannot be before {nameof(Start)}");
                }

                if (value > VotingPeriod.PeriodEnd)
                {
                    throw new ModelInvalidException(
                        nameof(End),
                        $"{nameof(End)} cannot be after the associated {nameof(VotingPeriod)}'s " +
                        $"{nameof(VotingPeriod.PeriodEnd)} date.");
                }

                _end = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="Revision"/> that is linked to <see cref="VotingPeriod"/>.
        /// </summary>
        public virtual Revision Revision { get; private set; }

        /// <summary>
        /// Gets the <see cref="VotingPeriod"/> the <see cref="Revision"/> is assigned to.
        /// </summary>
        public virtual VotingPeriod VotingPeriod { get; private set; }

        /// <summary>
        /// Ends voting on the <see cref="Revision"/> during the <see cref="VotingPeriod"/>.
        /// </summary>
        public void EndVoting()
        {
            End = DateTime.UtcNow;
        }
    }
}
