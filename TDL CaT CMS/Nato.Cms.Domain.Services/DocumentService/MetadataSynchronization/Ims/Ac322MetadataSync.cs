using System.Linq;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims.Models;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a AC/322 OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class Ac322MetadataSync : BaseMetadataSync<Ac322OpenXmlWordprocessingMetadataHandler>
    {
        private readonly ImsHeaderLogo m_headerLogo;

        private readonly IImsHeaderLogoService m_headerLogoService;

        /// <summary>
        /// Model containing the CMS metadata to sync.
        /// </summary>
        private readonly Ac322MetadataModel m_metadataModel;

        /// <summary>
        /// Creates a new metadata sync for AC/322 documents.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public Ac322MetadataSync(
            Revision ac322Revision, 
            Ac322OpenXmlWordprocessingMetadataHandler xmlHandler, 
            IImsHeaderLogoService headerLogoService, 
            ImsHeaderLogo headerLogo)
            : base(ac322Revision, xmlHandler)
        {
            m_headerLogoService = headerLogoService;
            m_headerLogo = headerLogo;
            m_metadataModel = new Ac322MetadataModel(Ac322Document);
        }

        /// <summary>
        /// The AC/322 document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document
        {
            get { return Revision.Document as Ac322Document; }
        }

        /// <summary>
        /// Updates metadata between an AC/322 OpenXML document and the CMS metadata.
        /// </summary>
        protected override void SyncAdditionalMetadata()
        {
            SetMetadataProperty(
                GetAc322DocumentTypeValue(), 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.Ac322DocumentType);

            SyncMetadataProperty(
                Revision, 
                revision => revision.DocumentNumberForRevision, 
                openXml => openXml.DocumentNumbers, 
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                m_metadataModel, 
                substructure => substructure.Ac322GroupIdentification, 
                openXml => openXml.GroupIdentification, 
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncMetadataProperty(
                Ac322Document, 
                ac322Document => ac322Document.Title, 
                openXml => openXml.DocumentSubject, 
                MetadataSourcePriority.PrioritiseDocumentProperty);

            SetMetadataPropertyIfNull(
                "Note by the Secretary", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.SignatureHeader);

            SetMetadataPropertyIfNull(
                "English", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.OriginalLanguage);

            SetMetadataPropertyIfNull(
                "Insert signature here...", 
                OpenXmlWordprocessingMetadataHandler, 
                openXml => openXml.SignatureBlock);

            SetActionOfficerMetadata();
        }

        private string GetAc322DocumentTypeValue()
        {
            string documentType = string.Empty;

            var baseDocument = GetAc322BaseDocument(Ac322Document);
            documentType = EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(baseDocument.SubType);

            return documentType;
        }

        /// <summary>
        /// Gets the base document for the AC322 document
        /// </summary>
        /// <param name="ac322Document"></param>
        /// <returns></returns>
        private Ac322Document GetAc322BaseDocument(Ac322Document ac322Document)
        {
            if (ac322Document.RelatedDocument == null)
            {
                return ac322Document;
            }
            else
            {
                return GetAc322BaseDocument(ac322Document.RelatedDocument);
            }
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

            if (m_headerLogo != null)
            {
                SetHeaderLogo(
                    OpenXmlWordprocessingMetadataHandler.WordprocessingDocument.MainDocumentPart.HeaderParts.First());
            }
        }

        /// <summary>
        /// Sets the AC/322 logo in the document header.
        /// </summary>
        /// <param name="headerDocumentPart">Header document part to update.</param>
        private void SetHeaderLogo(HeaderPart headerDocumentPart)
        {
            // Tag of the content control in the Word template.
            const string HEADER_LOGO_TAG = "Ac322HeaderLogo";

            var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(HEADER_LOGO_TAG);

            var blip = blockContainingLogo
                .Descendants<Drawing>().Single()
                .Descendants<Blip>().Single();

            var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
            var logoStream = m_headerLogoService.GetImsHeaderLogoStream(m_headerLogo);
            imagePart.FeedData(logoStream);

            blip.Embed = headerDocumentPart.GetIdOfPart(imagePart);

            // Removes placeholder button to insert an image into the content control.
            blockContainingLogo
                .Descendants<SdtProperties>().Single()
                .RemoveAllChildren<ShowingPlaceholder>();
        }
    }
}
