using System;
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
        /// <summary>
        /// Service to use to work with header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _headerLogoService;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322MetadataSync"/> class.
        /// </summary>
        /// <param name="ac322Revision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        /// <param name="headerLogoService">Service to use to work with header logos.</param>
        public Ac322MetadataSync(
            Revision ac322Revision,
            Ac322OpenXmlWordprocessingMetadataHandler xmlHandler,
            IImsHeaderLogoFileService headerLogoService)
            : base(ac322Revision, xmlHandler)
        {
            _headerLogoService = headerLogoService;
        }

        /// <summary>
        /// Gets the AC/322 document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document => Revision.Document as Ac322Document;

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
                Revision.ApprovedDate ?? DateTime.UtcNow,
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentDate);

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

            SetMetadataProperty(
                Ac322Document.FormattedAnnexes(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentAnnexes);

            SetMetadataProperty(
                Ac322Document.FormattedEnclosures(),
                OpenXmlWordprocessingMetadataHandler,
                openXml => openXml.DocumentEnclosures);

            SetContentControlBlockValue(
                OpenXmlWordprocessingMetadataHandler.WordprocessingDocument,
                "AnnexesEnclosuresFormatted",
                GenerateDocumentAnnexesEnclosuresBlock());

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

        /// <summary>
        /// Gets the type of the AC/322 document.
        /// </summary>
        /// <returns>Type of the AC/322 document</returns>
        private string GetAc322DocumentTypeValue()
        {
            var baseDocument = GetAc322BaseDocument(Ac322Document);
            return EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(baseDocument.SubType);
        }

        /// <summary>
        /// Gets the base document for the AC/322 document.
        /// </summary>
        /// <param name="ac322Document">Document to get the base of.</param>
        /// <returns>Base document for the passed document.</returns>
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
                const string headerLogoTag = "Ac322HeaderLogo";

                var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(headerLogoTag);

                var blip = blockContainingLogo
                    .Descendants<Drawing>().Single()
                    .Descendants<Blip>().Single();

                var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
                var logoStream = _headerLogoService.GetImsHeaderLogoStream(Ac322Document.HeaderLogo);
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

        /// <summary>
        /// Generates a Word formatted document annexes / enclosures block.
        /// </summary>
        /// <returns>The Word formatted document annexes / enclosures block.</returns>
        private SdtContentBlock GenerateDocumentAnnexesEnclosuresBlock()
        {
            var contentBlock = new SdtContentBlock();

            if (Ac322Document.Annexes.Any() || Ac322Document.Enclosures.Any())
            {
                foreach (var annex in Ac322Document.Annexes.OrderBy(annex => annex.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(
                                new Text($"Annex {annex.Position}:"),
                                new TabChar(),
                                new Text(annex.AttachedRevision.DocumentNumberForRevision))));
                }

                foreach (var enclosure in Ac322Document.Enclosures.OrderBy(enclosure => enclosure.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(
                                new Text($"Enclosure {enclosure.Position}:"),
                                new TabChar(),
                                new Text(enclosure.AttachedRevision.DocumentNumberForRevision))));
                }

                contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text(" ") { Space = SpaceProcessingModeValues.Preserve })));

                if (Ac322Document.Annexes.Any())
                {
                    var annexLabel = Ac322Document.Annexes.Count > 1 ? "Annexes" : "Annex";
                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{Ac322Document.Annexes.Count} {annexLabel}"))));
                }

                if (Ac322Document.Enclosures.Any())
                {
                    var enclosureLabel = Ac322Document.Enclosures.Count > 1 ? "Enclosures" : "Enclosure";
                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{Ac322Document.Enclosures.Count} {enclosureLabel}"))));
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
