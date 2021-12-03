using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision
{
    /// <summary>
    /// Updates metadata between a General Document and the CMS data store.
    /// </summary>
    internal class GeneralDocumentSync : BaseMetadataSync<DocumentRevisionMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public GeneralDocumentSync(Revision revision, DocumentRevisionMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var groupSubmittedTo = Revision.Document.Group;
            var documentOriginator = Revision.Document.Originator;

            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumber,
                handler => handler.DocumentNumber,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                groupSubmittedTo,
                group => group.DocumentPrefix,
                handler => handler.Group,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                documentOriginator,
                originator => originator.Abbreviation,
                handler => handler.Originator,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                Revision,
                revision => revision.RevisionNumber,
                handler => handler.Revision,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                Revision,
                revision => revision.Title,
                handler => handler.Title,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);
        }
    }
}
