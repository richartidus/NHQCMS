using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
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
            Property(cp => cp.DocFileId)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_DocFileId") {IsUnique = true}));
        }
    }
}
