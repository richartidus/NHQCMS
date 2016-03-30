using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the Classification model to the database structure
    /// </summary>
    internal class ClassificationMap : EntityTypeConfiguration<Classification>
    {
        public ClassificationMap()
        {
            ToTable("Classification");
            HasKey(classification => classification.Id);

            Property(classification => classification.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);

            Property(classification => classification.InternetTransmissible)
                .IsRequired();
        }
    }
}
