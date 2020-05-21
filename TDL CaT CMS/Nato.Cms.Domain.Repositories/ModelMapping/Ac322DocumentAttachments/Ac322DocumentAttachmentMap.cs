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
    internal class ImsDocumentAttachmentMap<T> : EntityTypeConfiguration<T>
        where T : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachmentMap{T}"/> class.
        /// </summary>
        protected ImsDocumentAttachmentMap()
        {
            // Create the name for the unique index on Ac322Document and AttachedRevision.
            var ac322DocumentReferencedRevisionUniqueIndexName =
                $"ix_{typeof(T).Name}" +
                $"_{nameof(ImsDocumentAttachment.ImsDocument)}" +
                $"_{nameof(ImsDocumentAttachment.AttachedRevision)}" +
                "_unique";

            // Unique index to ensure Ac322Document cannot have the same AttachedRevision more than once.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.ImsDocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 1) { IsUnique = true }));

            // Unique index to ensure AttachedRevision cannot be added multiple times to an Ac322Document.
            Property(ac322DocumentReferenceMap => ac322DocumentReferenceMap.AttachedRevisionId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(ac322DocumentReferencedRevisionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
