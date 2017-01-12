using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision.thing;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.Adapters
{
    internal class WordprocessingDocumentAdapter
        : CommonOpenXmlAdapter<WordprocessingDocument>, IOpenXmlMetadataAdapter
    {
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// ID of the style in Word to use for content in a Change Proposal list.
        /// </summary>
        private const string WORD_STYLE_CP_LIST_PARAGRAPH = "CPListParagraph";

        /// <summary>
        /// Text to use for a section which contains no information in a Change Proposal.
        /// </summary>
        private const string NONE_CONTENT = "None.";

        public WordprocessingDocumentAdapter(WordprocessingDocument document, IImsHeaderLogoFileService imsHeaderLogoFileService)
            : base(document)
        {
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        public string GetTitle()
        {
            return Package.PackageProperties.Title.GetWhitespaceAsNull();
        }

        public void SetTitle(string title)
        {
            Package.PackageProperties.Title = title;
        }

        public void SetDocumentReferences(IEnumerable<Ac322DocumentReference> references)
        {
            SetServerProperty("DocumentReferences", FormattedReferences(references));

            SetContentControlBlockValue(
                Package,
                "DocumentReferencesFormatted",
                GenerateDocumentReferencesBlock(references));
        }

        public void SetDocumentAnnexesEnclosurse(Ac322AnnexEnclosureHolder annexesEnclosures)
        {
            //SetServerProperty("DocumentAnnexes", FormattedReferences(annexesEnclosures.Annexes));

            SetContentControlBlockValue(
                Package,
                "AnnexesEnclosuresFormatted",
                GenerateDocumentAnnexesEnclosuresBlock(annexesEnclosures));

            //SetContentControlBlockValue(
            //    Package,
            //    "DocumentReferencesFormatted",
            //    GenerateDocumentReferencesBlock(references));
        }

        /// <summary>
        /// Generates a formatted references string.
        /// </summary>
        /// <returns>Formatted references string.</returns>
        public string FormattedReferences(IEnumerable<Ac322DocumentReference> references)
        {
            var returnValue = new StringBuilder();

            references = references.OrderBy(reference => reference.Position);
            foreach (var reference in references)
            {
                if (reference.Id != references.Last().Id)
                {
                    returnValue.AppendLine(reference.AttachedRevision.DocumentNumberForRevision);
                }
                else
                {
                    // This is the last reference, don't append a new line.
                    returnValue.Append(reference.AttachedRevision.DocumentNumberForRevision);
                }
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Generates a Word formatted document references block.
        /// </summary>
        /// <returns>The Word formatted document references block.</returns>
        private SdtContentBlock GenerateDocumentReferencesBlock(IEnumerable<Ac322DocumentReference> references)
        {
            var contentBlock = new SdtContentBlock();

            if (references.Any())
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text("References:"))));

                foreach (var reference in references.OrderBy(reference => reference.Position))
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
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentRun to use for the content control.</param>
        protected static void SetContentControlRunValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentRun newContent)
        {
            var sdtRuns = document.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.FirstOrDefault(
                run => run.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlRun != null)
            {
                controlRun.SdtContentRun = newContent;
                RemovePlaceholders(controlRun);
            }
        }

        /// <summary>
        /// Sets the value of a content control. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        protected static void SetContentControlBlockValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.FirstOrDefault(
                block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlBlock != null)
            {
                controlBlock.SdtContentBlock = newContent;
                RemovePlaceholders(controlBlock);
            }
        }

        /// <summary>
        /// Removes any ShowingPlaceholder elements from the passed element or it's descendants.
        /// </summary>
        /// <param name="element">The element to remove w:showingPlcHdr tags from.</param>
        private static void RemovePlaceholders(OpenXmlElement element)
        {
            var placeholderElements = element.Descendants<ShowingPlaceholder>();
            foreach (var placeholderElement in placeholderElements)
            {
                placeholderElement.Remove();
            }
        }

        /// <summary>
        /// Sets the AC/322 logo in the document header.
        /// </summary>
        /// <param name="headerDocumentPart">Header document part to update.</param>
        public void SetHeaderLogo(ImsHeaderLogo logo)
        {
            var headerDocumentPart = Package.MainDocumentPart.HeaderParts.First();

            if (logo != null)
            {
                // Tag of the content control in the Word template.
                const string headerLogoTag = "Ac322HeaderLogo";

                var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(headerLogoTag);

                var blip = blockContainingLogo
                    .Descendants<Drawing>().Single()
                    .Descendants<Blip>().Single();

                var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
                var logoStream = _imsHeaderLogoFileService.GetImsHeaderLogoStream(logo);
                imagePart.FeedData(logoStream);

                blip.Embed = headerDocumentPart.GetIdOfPart(imagePart);

                // Removes placeholder button to insert an image into the content control.
                blockContainingLogo
                    .Descendants<SdtProperties>().Single()
                    .RemoveAllChildren<ShowingPlaceholder>();
            }
        }

        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            SetContentControlBlockValue(
                Package,
                "AssociatedCPs",
                GetAssociatedCPsContentBlock(parentChangeProposal));
        }

        public void SetMovements(ChangeProposal changeProposal)
        {
            SetContentControlBlockValue(
                Package,
                "Movements",
                GetMovementsContentBlock(changeProposal));
        }

        public void SetCoordinatedImplementation(bool required)
        {
            SetServerProperty("CoordinatedImplementation", required.ToString().ToLower());
            SetContentControlRunValue(
                Package,
                "CoordinatedImplementationDisplay",
                GetCoordinatedImplementationContentRun(required));
        }

        public void SetPageCount()
        {
            SetContentControlRunValue(
                Package,
                "TotalPages",
                GetTotalPagesContentBlock());
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentRun GetTotalPagesContentBlock()
        {
            return new SdtContentRun(new Run(new Text(
                Package.ExtendedFilePropertiesPart.Properties.Pages.Text)));
        }

        /// <summary>
        /// Gets the content block for the Movements section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentBlock GetMovementsContentBlock(ChangeProposal changeProposal)
        {
            var lines = WriteMovementsContentBlockLines(changeProposal);

            if (lines != null)
            {
                var contentBlock = new SdtContentBlock();

                foreach (var line in lines)
                {
                    contentBlock.AppendChild(GetListParagraph(line));
                }

                return contentBlock;
            }
            else
            {
                return new SdtContentBlock(GetListParagraph(NONE_CONTENT));
            }
        }

        private IEnumerable<string> WriteMovementsContentBlockLines(ChangeProposal changeProposal)
        {
            var lines = default(IEnumerable<string>);

            try
            {
                var contentBlockWriter = new RecordOfMovementAndRevisionsDataBlockWriter();
                lines = contentBlockWriter.WriteDataBlock(changeProposal);
            }
            catch (Exception)
            {
                // silent fail for time being
            }

            return lines;
        }

        /// <summary>
        /// Generates a Word formatted document annexes / enclosures block.
        /// </summary>
        /// <returns>The Word formatted document annexes / enclosures block.</returns>
        private SdtContentBlock GenerateDocumentAnnexesEnclosuresBlock(Ac322AnnexEnclosureHolder holder)
        {
            var contentBlock = new SdtContentBlock();

            if (holder.Annexes.Any() || holder.Enclosures.Any())
            {
                foreach (var annex in holder.Annexes.OrderBy(annex => annex.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(
                                new Text($"Annex {annex.Position}:"),
                                new TabChar(),
                                new Text(annex.AttachedRevision.DocumentNumberForRevision))));
                }

                foreach (var enclosure in holder.Enclosures.OrderBy(enclosure => enclosure.Position))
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

                if (holder.Annexes.Any())
                {
                    var annexLabel = holder.Annexes.Count() > 1 ? "Annexes" : "Annex";

                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{holder.Annexes.Count()} {annexLabel}"))));
                }

                if (holder.Enclosures.Any())
                {
                    var enclosureLabel = holder.Enclosures.Count() > 1 ? "Enclosures" : "Enclosure";
                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{holder.Enclosures.Count()} {enclosureLabel}"))));
                }
            }
            else
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text(" ") { Space = SpaceProcessingModeValues.Preserve })));
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the Change Proposal.
        /// </summary>
        /// <param name="multiDocumentGroup">The MultiDocumentGroup the CP belongs to (null for no multi document group).</param>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentBlock GetAssociatedCPsContentBlock(ChangeProposal parentChangeProposal)
        {
            var contentBlock = new SdtContentBlock();

            if (parentChangeProposal.ChangeProposalGroup == null || !parentChangeProposal.ChangeProposalGroup.ChangeProposals.Any())
            {
                contentBlock.AppendChild(GetListParagraph(NONE_CONTENT));
            }
            else
            {
                foreach (var changeProposal in parentChangeProposal.ChangeProposalGroup.ChangeProposals)
                {
                    if (changeProposal.GetPublishedRevisions().Any() && !changeProposal.Equals(parentChangeProposal))
                    {
                        contentBlock.AppendChild(GetListParagraph(changeProposal.DocumentNumber));
                    }
                }
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets a paragraph element with the Change Proposal list paragraph styling applied.
        /// </summary>
        /// <param name="content">Text to use in the paragraph.</param>
        /// <returns>Paragraph with styling properties applied to it.</returns>
        private Paragraph GetListParagraph(string content)
        {
            var paragraph = new Paragraph(new Run(new Text(content)));
            paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = WORD_STYLE_CP_LIST_PARAGRAPH }));

            return paragraph;
        }

        /// <summary>
        /// Gets the content run for the Co-ordinated Implementation section of the Change Proposal.
        /// </summary>
        /// <returns>SdtContentRun containing co-ordinated implementation required / not required.</returns>
        private SdtContentRun GetCoordinatedImplementationContentRun(bool required)
        {
            return new SdtContentRun(new Run(new Text(GetCoordinatedImplementationDisplayText(required))));
        }

        /// <summary>
        /// Gets the string to show on the Change Proposal for Co-ordinated Implementation.
        /// </summary>
        /// <returns>Display text for co-ordinated implementation.</returns>
        private string GetCoordinatedImplementationDisplayText(bool required)
        {
            const string CIR_REQUIRED = "Required.";
            const string CIR_NOT_REQUIRED = "Not required.";

            return required ? CIR_REQUIRED : CIR_NOT_REQUIRED;
        }
    }
}
