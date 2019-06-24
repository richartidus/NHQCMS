using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ChangeProposalMap : EntityTypeConfiguration<ChangeProposal>
    {
        public ChangeProposalMap()
        {
            ToTable(nameof(ChangeProposal));

            HasKey(cp => cp.Id);
            Property(cp => cp.SequenceNumber).IsRequired();
            HasMany(cp => cp.CommentSheets).WithOptional();
            HasOptional(cp => cp.TargetEdition);
            HasRequired(cp => cp.ConfigurationItem);
            HasOptional(cp => cp.EditionIncorporatedIn);
        }
    }
}
