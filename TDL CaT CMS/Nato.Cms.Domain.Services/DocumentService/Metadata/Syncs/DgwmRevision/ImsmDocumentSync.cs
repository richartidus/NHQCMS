using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an IMSM Document and the CMS data store.
    /// </summary>
    internal class ImsmDocumentSync : BaseMetadataSync<ImsmDocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsmDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public ImsmDocumentSync(Revision revision, ImsmDocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private ImsmDocument ImsmDocument => Revision.Document as ImsmDocument;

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

            SetMetadataProperty(
                ImsmDocument.FormattedActionOfficers(),
                MetadataHandler,
                handler => handler.ActionOfficerName);

            SyncMetadataProperty(
                ImsmDocument,
                document => document.Addressee,
                handler => handler.Addressee,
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
                "Insert document annexes here...",
                MetadataHandler,
                handler => handler.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                MetadataHandler,
                handler => handler.CopyTo);
        }
    }
}
