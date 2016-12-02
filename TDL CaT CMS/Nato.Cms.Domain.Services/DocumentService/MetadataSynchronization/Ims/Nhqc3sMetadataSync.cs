using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a NHQC3S OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class Nhqc3sMetadataSync : BaseMetadataSync<Nhqc3sOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Creates a new metadata sync for NHQC3S documents.
        /// </summary>
        /// <param name="revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public Nhqc3sMetadataSync(Revision revision, Nhqc3sOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document domain model the revision is associated with.
        /// </summary>
        private Nhqc3sDocument Nhqc3sDocument
        {
            get { return Revision.Document as Nhqc3sDocument; }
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
                "Insert Document To here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentTo);

            SetMetadataPropertyIfNull(
                "Insert Document From here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentFrom);

            SyncMetadataProperty(
                Nhqc3sDocument,
                ac322Document => ac322Document.Title,
                openXml => openXml.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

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
                "Insert document attachments here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentAttachments);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.CopyTo);
        }
    }
}
