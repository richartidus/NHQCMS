using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the Releasability model
    /// </summary>
    internal class ReleasabilityMap : EntityTypeConfiguration<Releasability>
    {
        public ReleasabilityMap()
        {
            ToTable(nameof(Releasability));

            HasKey(releasability => releasability.Id);

            Property(releasability => releasability.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(Releasability.NameMaxLength);
        }
    }
}
