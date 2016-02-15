using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the Releasability model
    /// </summary>
    internal class ReleasabilityMap : EntityTypeConfiguration<Releasability>
    {
        public ReleasabilityMap()
        {
            ToTable("Releasability");
            HasKey(releasability => releasability.Id);

            Property(releasability => releasability.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index", 
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);
        }
    }
}
