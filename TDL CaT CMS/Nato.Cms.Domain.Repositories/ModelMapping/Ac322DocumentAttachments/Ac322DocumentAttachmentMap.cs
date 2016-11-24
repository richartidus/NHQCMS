using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentAttachment"/> domain object and the database.
    /// </summary>
    /// <typeparam name="T">Type of the <see cref="Ac322DocumentAttachment"/> being mapped.</typeparam>
    internal class Ac322DocumentAttachmentMap<T> : EntityTypeConfiguration<T>
        where T : Ac322DocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachmentMap{T}"/> class.
        /// </summary>
        protected Ac322DocumentAttachmentMap()
        {
            // Create the name for the unique index on Ac322Document and AttachedRevision.
            // TODO: Fix index name by using .Name instead of .BaseType (dots in name cause issues in SQL statements).
            var ac322DocumentReferencedRevisionUniqueIndexName =
                $"ix_{typeof(T).BaseType}" +
                $"_{nameof(Ac322DocumentAttachment.Ac322Document)}" +
                $"_{nameof(Ac322DocumentAttachment.AttachedRevision)}" +
                "_unique";

            // Unique index to ensure Ac322Document cannot have the same AttachedRevision more than once.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.Ac322DocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 1) { IsUnique = true }));

            // Unique index to ensure AttachedRevision cannot be added multiple times to an Ac322Document.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.AttachedRevisionId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
