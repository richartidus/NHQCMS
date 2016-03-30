using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class VotingHistoyMap : EntityTypeConfiguration<VotingHistory>
    {
        public VotingHistoyMap()
        {
            ToTable("VotingHistory");
            HasKey(vh => vh.Id);
            Property(vh => vh.DocumentVotingId).IsRequired();
            Property(vh => vh.SectionId).IsRequired();
            Property(vh => vh.NationId).IsRequired();
            Property(vh => vh.VoteDate).IsRequired();
        }
    }
}
