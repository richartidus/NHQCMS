using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class VotingHistoyMap : EntityTypeConfiguration<VotingHistory>
    {
        public VotingHistoyMap()
        {
            ToTable(nameof(VotingHistory));

            HasKey(vh => vh.Id);

            HasRequired(votingHistory => votingHistory.RevisionVotingPeriodLink);

            Property(vh => vh.SectionId).IsRequired();
            Property(vh => vh.VotingEntityId).IsRequired();
            Property(vh => vh.VoteDate).IsRequired();
        }
    }
}
