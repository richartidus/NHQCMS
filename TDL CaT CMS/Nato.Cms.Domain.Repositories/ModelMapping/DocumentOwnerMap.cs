using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Database mapping information for particpating entities
    /// </summary>
    internal class DocumentOwnerMap : EntityTypeConfiguration<DocumentOwner>
    {
        /// <summary>
        /// Nato Entity mapping for EF
        /// </summary>
        public DocumentOwnerMap()
        {
            ToTable("DocumentOwner");

            Property(entity => entity.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_name") { IsUnique = true }))
                .HasMaxLength(DocumentOwner.NameMaxLength);

            Property(entity => entity.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .HasMaxLength(10);
        }
    }
}
