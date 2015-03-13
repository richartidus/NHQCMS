using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class ChangeProposalMap:EntityTypeConfiguration<ChangeProposal>
    {
        public ChangeProposalMap()
        {
            ToTable("ChangeProposal");
            HasKey(cp => cp.Id);
            Property(cp => cp.Number).IsRequired();
            HasMany(cp => cp.CommentSheets).WithOptional();
            HasOptional(cp => cp.TargetEdition);
            HasRequired(cp => cp.ConfigurationItem);
            HasOptional(cp => cp.EditionIncorporatedIn);
            Property(cp => cp.LongNumber).IsRequired();
        }
    }
}
