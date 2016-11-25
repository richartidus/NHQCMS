using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Voting
{
    /// <summary>
    /// Configures the mapping between the <see cref="RevisionVotingPeriodLink"/> domain object and the database.
    /// </summary>
    internal class RevisionVotingPeriodLinkMap : EntityTypeConfiguration<RevisionVotingPeriodLink>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodLinkMap"/> class.
        /// </summary>
        public RevisionVotingPeriodLinkMap()
        {
            ToTable(nameof(RevisionVotingPeriodLink));

            HasKey(revisionVotingPeriodLink => revisionVotingPeriodLink.Id);

            HasRequired(revisionVotingPeriodLink => revisionVotingPeriodLink.Revision);
            HasRequired(revisionVotingPeriodLink => revisionVotingPeriodLink.VotingPeriod);

            // Dates are required. Also set precision to 0 since milliseconds are not used.
            Property(revisionVotingPeriodLink => revisionVotingPeriodLink.Start)
                .IsRequired()
                .HasPrecision(0);
            Property(revisionVotingPeriodLink => revisionVotingPeriodLink.End)
                .IsRequired()
                .HasPrecision(0);
        }
    }
}
