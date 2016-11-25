using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ChangeProposalGroupBaseMapping : EntityTypeConfiguration<ChangeProposalGroupBase>
    {
        public ChangeProposalGroupBaseMapping()
        {
            ToTable(nameof(ChangeProposalGroupBase));

            HasKey(g => g.Id);
            Property(g => g.Number).IsRequired();

            HasRequired(g => g.Group);

            HasMany(g => g.ChangeProposals)
                .WithOptional(cp => cp.ChangeProposalGroup);

            HasMany(g => g.CommentSheets)
                .WithOptional();
        }
    }
}
