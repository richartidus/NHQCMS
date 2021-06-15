using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Database mapping information for particpating entities
    /// </summary>
    internal class DocumentOwnerMap : EntityTypeConfiguration<DocumentOwner>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwnerMap"/> class.
        /// </summary>
        public DocumentOwnerMap()
        {
            ToTable(nameof(DocumentOwner));

            HasOptional(documentOwner => documentOwner.Owner)
                .WithMany(user => user.DocumentsOwned);

            Property(entity => entity.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .HasMaxLength(10);
        }
    }
}
