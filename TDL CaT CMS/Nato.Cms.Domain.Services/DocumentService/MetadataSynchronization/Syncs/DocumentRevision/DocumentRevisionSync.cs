using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DocumentRevision;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Syncs;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync.DocumentRevision
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML document for a capability team.
    /// </summary>
    /// <typeparam name="TMetadataHandler">The type of capability team metadata handler for the OpenXML document.</typeparam>
    internal class DocumentRevisionSync<TMetadataHandler> : BaseMetadataSync<TMetadataHandler>
        where TMetadataHandler : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRevisionSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The CMS revision model to be updated.</param>
        /// <param name="openXmlMetadataHandler">The handler to use when updating the OpenXML document.</param>
        public DocumentRevisionSync(Revision revision, TMetadataHandler openXmlMetadataHandler)
            : base(revision, openXmlMetadataHandler)
        {
        }

        /// <summary>
        /// Updates metadata related to all Capability Team documents.
        /// If overridden by implementations to add more metadata ensure base.SyncAdditionalMetadata() is called.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var groupSubmittedTo = Revision.Document.Group;
            var documentOriginator = Revision.Document.Originator;
            var meetingSubmittedTo = Revision.Meeting;

            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumber,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                groupSubmittedTo,
                group => group.DocumentPrefix,
                openXml => openXml.Group,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                meetingSubmittedTo,
                meeting => meeting.Number,
                openXml => openXml.Meeting,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                documentOriginator,
                originator => originator.Abbreviation,
                openXml => openXml.Originator,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                Revision,
                revision => revision.RevisionNumber,
                openXml => openXml.Revision,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);
        }
    }
}
