using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync.Ims
{
    /// <summary>
    /// Updates metadata between a IMSWM OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ImswmMetadataSync : BaseWordprocessingMetadataSync<ImswmOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Creates a new metadata sync for IMSWM documents.
        /// </summary>
        /// <param name="revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ImswmMetadataSync(Revision revision, ImswmOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document domain model the revision is associated with.
        /// </summary>
        private ImswmDocument ImswmDocument
        {
            get { return Revision.Document as ImswmDocument; }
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
                ImswmDocument.FormattedAction(),
                OpenXmlMetadataHandler,
                openXml => openXml.SilenceProcedure);

            SetActionOfficerMetadata();

            SetMetadataPropertyIfNull(
                "Insert downgrade instructions here...",
                OpenXmlMetadataHandler,
                openXml => openXml.DowngradeInstructions);

            SyncMetadataProperty(
                ImswmDocument,
                document => document.Addressee,
                openXml => openXml.Addressee,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

            SetMetadataPropertyIfNull(
                "Insert document references here...",
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentReferences);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                OpenXmlMetadataHandler,
                openXml => openXml.SignatureBlock);

            SetMetadataPropertyIfNull(
                "Insert document enclosures here...",
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentEnclosures);

            SetMetadataPropertyIfNull(
                "Insert document annexes here...",
                OpenXmlMetadataHandler,
                openXml => openXml.DocumentAnnexes);

            SetMetadataPropertyIfNull(
                "Insert Copy To here...",
                OpenXmlMetadataHandler,
                openXml => openXml.CopyTo);
        }

        /// <summary>
        /// Formats the name of the action officer and updates the metadata.
        /// </summary>
        private void SetActionOfficerMetadata()
        {
            SetMetadataProperty(
                ImswmDocument.FormattedActionOfficers(),
                OpenXmlMetadataHandler,
                openXml => openXml.ActionOfficerName);
        }
    }
}
