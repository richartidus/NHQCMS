using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class SectionMap : EntityTypeConfiguration<Section>
    {
        public SectionMap()
        {
            ToTable(nameof(Section));

            HasKey(m => m.Id);
            Property(m => m.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(1);
            Property(m => m.Active).IsRequired();
            Property(m => m.AllowVote).IsRequired();
            Property(m => m.MovementOrder)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_order") { IsUnique = true }));
        }
    }
}
