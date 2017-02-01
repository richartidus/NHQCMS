using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an NHQC3S Document and the CMS data store.
    /// </summary>
    internal class Nhqc3sDocumentSync : BaseMetadataSync<Nhqc3sDocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public Nhqc3sDocumentSync(Revision revision, Nhqc3sDocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private Nhqc3sDocument Nhqc3sDocument => Revision.Document as Nhqc3sDocument;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumberForRevision,
                handler => handler.DocumentNumber,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert Document To here...",
                MetadataHandler,
                handler => handler.DocumentTo);

            SetMetadataPropertyIfNull(
                "Insert Document From here...",
                MetadataHandler,
                handler => handler.DocumentFrom);

            SyncMetadataProperty(
                Nhqc3sDocument,
                ac322Document => ac322Document.Title,
                handler => handler.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                MetadataHandler,
                handler => handler.DocumentReferences);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                MetadataHandler,
                handler => handler.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert document attachments here...",
                MetadataHandler,
                handler => handler.DocumentAttachments);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                MetadataHandler,
                handler => handler.CopyTo);
        }
    }
}
