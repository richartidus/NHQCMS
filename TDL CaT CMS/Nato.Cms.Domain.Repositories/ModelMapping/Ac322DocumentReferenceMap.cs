using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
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

            // Create the name for the unique index on Ac322Document and ReferencedRevision.
            var ac322DocumentReferencedRevisionUniqueIndexName =
                $"ix_{nameof(Ac322DocumentReference)}" +
                $"_{nameof(Ac322DocumentReference.Ac322Document)}" +
                $"_{nameof(Ac322DocumentReference.ReferencedRevision)}" +
                "_unique";

            // Unique index to ensure Ac322Document cannot have the same ReferencedRevision more than once.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.Ac322DocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 1) { IsUnique = true }));

            // Unique index to ensure ReferencedRevision cannot be added multiple times to an Ac322Document.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.ReferencedRevisionId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
