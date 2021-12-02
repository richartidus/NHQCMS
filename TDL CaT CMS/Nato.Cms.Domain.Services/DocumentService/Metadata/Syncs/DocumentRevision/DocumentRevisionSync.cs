using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DocumentRevision
{
    /// <summary>
    /// Updates metadata between an capability team document and the CMS data store.
    /// </summary>
    /// <typeparam name="TMetadataHandler">
    /// The type of capability team metadata handler for the OpenXML document.
    /// </typeparam>
    internal class DocumentRevisionSync<TMetadataHandler> : BaseMetadataSync<TMetadataHandler>
        where TMetadataHandler : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRevisionSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public DocumentRevisionSync(Revision revision, TMetadataHandler metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Updates metadata related to all Capability Team documents.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        /// <remarks>
        /// If overridden by implementations to add more metadata ensure base.SyncAdditionalMetadata() is called.
        /// </remarks>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var groupSubmittedTo = Revision.Document.Group;
            var documentOriginator = Revision.Document.Originator;
            var meetingSubmittedTo = Revision.Meeting;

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
                meetingSubmittedTo,
                meeting => meeting.Number,
                handler => handler.Meeting,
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
