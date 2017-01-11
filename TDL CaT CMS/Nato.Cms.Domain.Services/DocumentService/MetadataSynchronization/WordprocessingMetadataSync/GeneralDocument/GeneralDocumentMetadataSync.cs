using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.DocumentRevision;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.GeneralDocument
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML document for a <see cref="GeneralDocument"/>.
    /// </summary>
    internal class GeneralDocumentMetadataSync : BaseWordprocessingMetadataSync<DocumentRevisionMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentMetadataSync"/> class.
        /// </summary>
        /// <param name="revision">The CMS revision model to be updated.</param>
        /// <param name="handler">The handler to use when updating the OpenXML document.</param>
        public GeneralDocumentMetadataSync(Revision revision, DocumentRevisionMetadata handler)
            : base(revision, handler)
        {
        }

        /// <summary>
        /// Updates metadata between an OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            var groupSubmittedTo = Revision.Document.Group;

            var documentOriginator = Revision.Document.Originator;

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
