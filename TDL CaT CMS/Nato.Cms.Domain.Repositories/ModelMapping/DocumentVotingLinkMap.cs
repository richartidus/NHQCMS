using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class DocumentVotingLinkMap : EntityTypeConfiguration<DocumentVotingLink>
    {
        public DocumentVotingLinkMap()
        {
            ToTable("DocumentVotingLink");
            HasKey(dvl => dvl.Id);
            Property(dvl => dvl.VotingPeriodId).IsRequired();
            Property(dvl => dvl.VotingEnded).IsRequired();
            Property(dvl => dvl.VotingStarted).IsRequired();
            Property(dvl => dvl.RevisionId).IsRequired();
        }
    }
}
