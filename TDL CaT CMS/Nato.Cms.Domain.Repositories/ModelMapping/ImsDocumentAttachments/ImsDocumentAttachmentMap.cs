using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.ImsDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.ImsDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="ImsDocumentAttachment"/> domain object and the database.
    /// </summary>
    /// <typeparam name="T">Type of the <see cref="ImsDocumentAttachment"/> being mapped.</typeparam>
    internal class ImsDocumentAttachmentMap<T> : EntityTypeConfiguration<T>
        where T : ImsDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentAttachmentMap{T}"/> class.
        /// </summary>
        protected ImsDocumentAttachmentMap()
        {
            // Create the name for the unique index on ImsDocument and AttachedRevision.
            var imsDocumentReferencedRevisionUniqueIndexName =
                $"ix_{typeof(T).Name}" +
                $"_{nameof(ImsDocumentAttachment.ImsDocument)}" +
                $"_{nameof(ImsDocumentAttachment.AttachedRevision)}" +
                "_unique";

            // Unique index to ensure Ac322Document cannot have the same AttachedRevision more than once.
            Property(imsDocumentReferenceMap => imsDocumentReferenceMap.ImsDocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(imsDocumentReferencedRevisionUniqueIndexName, 1) { IsUnique = true }));

            // Unique index to ensure AttachedRevision cannot be added multiple times to an Ac322Document.
            Property(imsDocumentReferenceMap => imsDocumentReferenceMap.AttachedRevisionId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(imsDocumentReferencedRevisionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
