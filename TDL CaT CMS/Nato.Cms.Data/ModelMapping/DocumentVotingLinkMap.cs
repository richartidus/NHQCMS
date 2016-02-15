using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentVotingLinkMap:EntityTypeConfiguration<DocumentVotingLink>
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
