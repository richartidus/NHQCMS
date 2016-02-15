using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a IMSWM OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ImswmMetadataSync : BaseMetadataSync<ImswmOpenXmlWordprocessingMetadataHandler>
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
        protected override void SyncAdditionalMetadata()
        {
            SyncMetadataProperty(
                Revision, 
                revision => revision.DocumentNumberForRevision, 
                openXml => openXml.DocumentNumber, 
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SetMetadataPropertyIfNull(
                "Insert silence procedure here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.SilenceProcedure);

            SetActionOfficerMetadata();

            SetMetadataPropertyIfNull(
                "Insert downgrade instructions here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.DowngradeInstructions);

            SyncMetadataProperty(
                ImswmDocument, 
                document => document.Addressee, 
                openXml => openXml.Addressee, 
                MetadataSourcePriority.PrioritiseDocumentProperty);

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
            var actionOfficer = ImswmDocument.ActionOfficer;
            var formattedActionOfficerName = string.Format(
                "{0} {1}. {2}, {3}", 
                actionOfficer.NatoRankTitle.Name, 
                actionOfficer.FirstName[0], 
                actionOfficer.LastName, 
                actionOfficer.GetParticipatingEntity().Abbreviation);

            SetMetadataProperty(
                formattedActionOfficerName, 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.ActionOfficerName);
        }
    }
}
