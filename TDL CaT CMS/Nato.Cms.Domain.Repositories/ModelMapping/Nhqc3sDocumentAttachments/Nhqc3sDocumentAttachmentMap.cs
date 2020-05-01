using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Nhqc3sDocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Nhqc3sDocumentAttachment"/> domain object and the database.
    /// </summary>
    /// <typeparam name="T">Type of the <see cref="Nhqc3sDocumentAttachment"/> being mapped.</typeparam>
    internal class Nhqc3sDocumentAttachmentMap<T> : EntityTypeConfiguration<T>
        where T : Nhqc3sDocumentAttachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAttachmentMap{T}"/> class.
        /// </summary>
        protected Nhqc3sDocumentAttachmentMap()
        {
            // Create the name for the unique index on Nhqc3sDocument and AttachedRevision.
            var nhqc3sDocumentReferencedRevisionUniqueIndexName =
                $"ix_{typeof(T).Name}" +
                $"_{nameof(Nhqc3sDocumentAttachment.Nhqc3sDocument)}" +
                $"_{nameof(Nhqc3sDocumentAttachment.AttachedRevision)}" +
                "_unique";

            // Unique index to ensure Nhqc3sDocument cannot have the same AttachedRevision more than once.
            Property(nhqc3sDocumentReferenceMap => nhqc3sDocumentReferenceMap.Nhqc3sDocumentId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(nhqc3sDocumentReferencedRevisionUniqueIndexName, 1) { IsUnique = true }));

            // Unique index to ensure AttachedRevision cannot be added multiple times to an Nhqc3sDocument.
            Property(nhqc3sDocumentReferenceMap => nhqc3sDocumentReferenceMap.AttachedRevisionId).HasColumnAnnotation(
                "Index",
                new IndexAnnotation(new IndexAttribute(nhqc3sDocumentReferencedRevisionUniqueIndexName, 2) { IsUnique = true }));
        }
    }
}
