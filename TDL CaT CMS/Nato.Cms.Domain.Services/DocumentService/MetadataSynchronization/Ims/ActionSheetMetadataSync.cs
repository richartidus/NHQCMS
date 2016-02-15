using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a Action Sheet OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class ActionSheetMetadataSync : BaseMetadataSync<ActionSheetOpenXmlWordprocessingMetadataHandler>
    {
        /// <summary>
        /// Creates a new metadata sync for Action Sheet documents.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ActionSheetMetadataSync(
            Revision ac322Revision, 
            ActionSheetOpenXmlWordprocessingMetadataHandler xmlHandler)
            : base(ac322Revision, xmlHandler)
        {
        }

        /// <summary>
        /// The document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document
        {
            get { return Revision.Document as Ac322Document; }
        }

        /// <summary>
        /// Updates metadata between an OpenXML document and the CMS metadata.
        /// </summary>
        protected override void SyncAdditionalMetadata()
        {
            var documentOriginator = Ac322Document.Originator;

            SetMetadataPropertyIfNull(
                "Insert signature here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.SignatureBlock);

            SetActionOfficerMetadata();

            SyncMetadataProperty(
                documentOriginator, 
                originator => originator.Name, 
                openXml => openXml.Originator, 
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                Ac322Document, 
                document => document.Addressee, 
                openXml => openXml.Addressee, 
                MetadataSourcePriority.PrioritiseDocumentProperty);

            SetMetadataPropertyIfNull(
                "Insert Seen By here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.SeenBy);

            SetMetadataPropertyIfNull(
                "Insert Concurrence By here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.ConcurrenceBy);

            SetMetadataPropertyIfNull(
                "Insert Input From here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.InputFrom);
        }

        /// <summary>
        /// Formats the name of the action officer and updates the metadata.
        /// </summary>
        private void SetActionOfficerMetadata()
        {
            var actionOfficer = Ac322Document.ActionOfficer;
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
