using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a MCM OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class McmMetadataSync : BaseMetadataSync<McmOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Creates a new metadata sync for MCM documents.
        /// </summary>
        /// <param name="revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public McmMetadataSync(Revision revision, McmOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document domain model the revision is associated with.
        /// </summary>
        private McmDocument McmDocument
        {
            get { return Revision.Document as McmDocument; }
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
                "Insert document annexes here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.CopyTo);

            SetActionOfficerMetadata();
        }

        /// <summary>
        /// Formats the name of the action officer and updates the metadata.
        /// </summary>
        private void SetActionOfficerMetadata()
        {
            SetMetadataProperty(
                McmDocument.FormattedActionOfficers(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.ActionOfficerName);
        }
    }
}
