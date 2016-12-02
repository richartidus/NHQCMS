using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a IMSM OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ImsmMetadataSync : BaseMetadataSync<ImsmOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Creates a new metadata sync for IMSM documents.
        /// </summary>
        /// <param name="revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ImsmMetadataSync(Revision revision, ImsmOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document domain model the revision is associated with.
        /// </summary>
        private ImsmDocument ImsmDocument
        {
            get { return Revision.Document as ImsmDocument; }
        }

        /// <summary>
        /// Updates metadata between the OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumber,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetActionOfficerMetadata();

            SyncMetadataProperty(
                ImsmDocument,
                document => document.Addressee,
                openXml => openXml.Addressee,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataProperty(
                Revision.ApprovedDate ?? DateTime.UtcNow,
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentDate);

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentReferences);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert document annexes here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.CopyTo);
        }

        /// <summary>
        /// Formats the name of the action officer and updates the metadata.
        /// </summary>
        private void SetActionOfficerMetadata()
        {
            SetMetadataProperty(
                ImsmDocument.FormattedActionOfficers(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.ActionOfficerName);
        }
    }
}
