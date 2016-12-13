using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims
{
    /// <summary>
    /// Updates metadata between a AC/322 OpenXML Word Processing document and the CMS data store.
    /// </summary>
    internal class Ac322MetadataSync : BaseMetadataSync<Ac322OpenXmlWordprocessingMetadataHandler>
    {
        private readonly IImsHeaderLogoFileService m_headerLogoService;

        /// <summary>
        /// Creates a new metadata sync for AC/322 documents.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public Ac322MetadataSync(
            Revision ac322Revision,
            Ac322OpenXmlWordprocessingMetadataHandler xmlHandler,
            IImsHeaderLogoFileService headerLogoService)
            : base(ac322Revision, xmlHandler)
        {
            m_headerLogoService = headerLogoService;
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
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SetMetadataProperty(
                GetAc322DocumentTypeValue(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.Ac322DocumentType);

            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumbers,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                GetInvitedSuffix(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentNumberSuffix);

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.DocumentHeader,
                openXml => openXml.GroupIdentification,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.Title,
                openXml => openXml.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                Ac322Document.FormattedAction(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.SilenceProcedure);

            SetMetadataProperty(
                Ac322Document.FormattedReferences(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentReferences);

            SetContentControlBlockValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "DocumentReferencesFormatted",
                GenerateDocumentReferencesBlock());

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

            SetHeaderLogo(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument.MainDocumentPart.HeaderParts.First());
        }

        /// <summary>
        /// Gets the string to use for
        /// <see cref="Ac322OpenXmlWordprocessingMetadataHandler.DocumentNumberSuffix"/>.
        /// </summary>
        /// <returns>" (INV)" if document involves invited nations. Blank string otherwise.</returns>
        private string GetInvitedSuffix()
        {
            var invitedSuffix = string.Empty;

            if (Ac322Document.Invited)
            {
                invitedSuffix = " (INV)";
            }

            return invitedSuffix;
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
            SetMetadataProperty(
                Ac322Document.FormattedActionOfficers(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.ActionOfficerName);
        }

        /// <summary>
        /// Sets the AC/322 logo in the document header.
        /// </summary>
        /// <param name="headerDocumentPart">Header document part to update.</param>
        private void SetHeaderLogo(HeaderPart headerDocumentPart)
        {
            if (Ac322Document.HeaderLogo != null)
            {
                // Tag of the content control in the Word template.
                const string HEADER_LOGO_TAG = "Ac322HeaderLogo";

                var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(HEADER_LOGO_TAG);

                var blip = blockContainingLogo
                    .Descendants<Drawing>().Single()
                    .Descendants<Blip>().Single();

                var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
                var logoStream = m_headerLogoService.GetImsHeaderLogoStream(Ac322Document.HeaderLogo);
                imagePart.FeedData(logoStream);

                blip.Embed = headerDocumentPart.GetIdOfPart(imagePart);

                // Removes placeholder button to insert an image into the content control.
                blockContainingLogo
                    .Descendants<SdtProperties>().Single()
                    .RemoveAllChildren<ShowingPlaceholder>();
            }
        }

        /// <summary>
        /// Generates a Word formatted document references block.
        /// </summary>
        /// <returns>The Word formatted document references block.</returns>
        private SdtContentBlock GenerateDocumentReferencesBlock()
        {
            var contentBlock = new SdtContentBlock();

            if (Ac322Document.References.Any())
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text("References:"))));

                foreach (var reference in Ac322Document.References.OrderBy(reference => reference.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "DocumentReferenceList" }),
                            new Run(new Text(reference.AttachedRevision.DocumentNumberForRevision))));
                }
            }
            else
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text(" ") { Space = SpaceProcessingModeValues.Preserve })));
            }

            return contentBlock;
        }
    }
}
