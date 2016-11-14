using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Documents
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentReference"/> domain object and the database.
    /// </summary>
    internal class Ac322DocumentReferenceMap : EntityTypeConfiguration<Ac322DocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceMap"/> class.
        /// </summary>
        public Ac322DocumentReferenceMap()
        {
            ToTable(nameof(Ac322DocumentReference));

            // Create the name for the unique index on Ac322Document and ReferencedDocument.
            var ac322DocumentReferencedDocumentUniqueIndexName =
                $"ix_{nameof(Ac322DocumentReference)}" +
                $"_{nameof(Ac322DocumentReference.Ac322Document)}" +
                $"_{nameof(Ac322DocumentReference.ReferencedDocument)}" +
                "_unique";

            // Create the name for the unique index on Ac322Document and Position.
            var ac322DocumentPositionUniqueIndexName =
                $"ix_{nameof(Ac322DocumentReference)}" +
                $"_{nameof(Ac322DocumentReference.Ac322Document)}" +
                $"_{nameof(Ac322DocumentReference.Position)}" +
                "_unique";

            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.Ac322DocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(
                    new[]
                    {
                        // Unique index to ensure Ac322Document cannot have the same ReferencedDocument more than once.
                        new IndexAttribute(ac322DocumentReferencedDocumentUniqueIndexName, 1) { IsUnique = true },

                        // Unique index to ensure Ac322Document cannot have Positions with the same value.
                        new IndexAttribute(ac322DocumentPositionUniqueIndexName, 1) { IsUnique = true }
                    }));

            // Unique index to ensure ReferencedDocument cannot be added multiple times to an Ac322Document.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.ReferencedDocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedDocumentUniqueIndexName, 2) { IsUnique = true }));

            // Unique index to ensure Position cannot occur multiple times on the same Ac322Document.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.Position).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentPositionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
