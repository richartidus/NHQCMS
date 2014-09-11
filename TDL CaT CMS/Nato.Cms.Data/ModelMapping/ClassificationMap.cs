using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Maps the Classification model to the database structure
    /// </summary>
    class ClassificationMap : EntityTypeConfiguration<Classification>
    {
        public ClassificationMap()
        {
            this.ToTable("Classification");
            this.HasKey(classification => classification.Id);

            this.Property(classification => classification.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);

            this.Property(classification => classification.InternetTransmissible)
                .IsRequired();
        }
    }
}
