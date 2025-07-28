using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Adapter to work with metadata within a <see cref="WordprocessingDocument"/>.
    /// </summary>
    internal class WordprocessingDocumentAdapter : CommonOpenXmlAdapter<WordprocessingDocument>, IMetadataAdapter
    {
        /// <summary>
        /// Text to use for a section which contains no information.
        /// </summary>
        private const string NoneContent = "None.";

        /// <summary>
        /// Service to use when working with <see cref="ImsHeaderLogo"/>s.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoFileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WordprocessingDocumentAdapter"/> class.
        /// </summary>
        /// <param name="document">Document containing metadata to work with.</param>
        /// <param name="imsHeaderLogoFileService">
        /// Service to use when working with <see cref="ImsHeaderLogo"/>s.
        /// </param>
        public WordprocessingDocumentAdapter(
            WordprocessingDocument document,
            IImsHeaderLogoFileService imsHeaderLogoFileService)
            : base(document)
        {
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WordprocessingDocumentAdapter"/> class.
        /// </summary>
        /// <param name="document">Document containing metadata to work with.</param>
        /// <param name="imsHeaderLogoFileService">
        /// Service to use when working with <see cref="ImsHeaderLogo"/>s.
        /// </param>
        /// <param name="isExistingDraft">
        /// Indicates whether the draft exists.
        /// </param>
        public WordprocessingDocumentAdapter(
            WordprocessingDocument document,
            IImsHeaderLogoFileService imsHeaderLogoFileService,
            bool isExistingDraft)
            : base(document)
        {
            _imsHeaderLogoFileService = imsHeaderLogoFileService;
            IsExistingDraft = isExistingDraft;
        }

        /// <summary>
        /// Gets a value indicating whether the adapter modifies the stream.
        /// </summary>
        public bool ModifiesStream => true;

        /// <summary>
        /// Sets the Title metadata.
        /// </summary>
        /// <param name="title">New value for the metadata.</param>
        public override void SetTitle(string title)
        {
            base.SetTitle(title);

            SetContentControlBlockValue(
                "DescriptiveTitle",
                new SdtContentBlock(WordprocessingMLHelper.QuickParagraphCreateWithStyle(title, "Title")));
        }

        /// <summary>
        /// Sets the Document References metadata.
        /// </summary>
        /// <param name="documentWithReferences">
        /// Document containing references to get the new value for the metadata from.
        /// </param>
        public void SetDocumentReferences(Ac322Document documentWithReferences)
        {
            SetServerProperty("DocumentReferences", documentWithReferences.FormattedReferences());

            SetContentControlBlockValue(
                "DocumentReferencesFormatted",
                GenerateDocumentReferencesBlock(documentWithReferences.References));
        }

        /// <summary>
        /// Sets the Document SignatureBlock1 metadata.
        /// </summary>
        /// <param name="value">
        /// Value for the metadata.
        /// </param>
        public void SetSignatureBlock1(string value)
        {
            SetContentControlBlockValue(
                "SignatureBlock1",
                new SdtContentBlock(WordprocessingMLHelper.QuickParagraphCreateWithStyle(value, "Normal")));
        }

        /// <summary>
        /// Sets the Document SignatureBlock2 metadata.
        /// </summary>
        /// <param name="value">
        /// Value for the metadata.
        /// </param>
        public void SetSignatureBlock2(string value)
        {
            SetContentControlBlockValue(
                "SignatureBlock2",
                new SdtContentBlock(WordprocessingMLHelper.QuickParagraphCreateWithStyle(value, "Normal")));
        }


        /// <summary>
        /// Sets the Document Annexes and Enclosures metadata.
        /// </summary>
        /// <param name="documentWithAnnexesEnclosures">New value for the metadata.</param>
        public void SetDocumentAnnexesEnclosures(Ac322Document documentWithAnnexesEnclosures)
        {
            SetServerProperty("DocumentAnnexes", documentWithAnnexesEnclosures.FormattedAnnexes());
            SetServerProperty("DocumentEnclosures", documentWithAnnexesEnclosures.FormattedEnclosures());

            SetContentControlBlockValue("AnnexesEnclosuresFormatted", GenerateDocumentAnnexesEnclosuresBlock(
                documentWithAnnexesEnclosures.Annexes,
                documentWithAnnexesEnclosures.Enclosures));
        }

        /// <summary>
        /// Sets the HeaderLogo metadata.
        /// </summary>
        /// <param name="headerLogo">New value for the metadata.</param>
        public void SetHeaderLogo(ImsHeaderLogo headerLogo)
        {
            var headerDocumentPart = Package.MainDocumentPart.HeaderParts.First();

            if (headerLogo != null)
            {
                // Tag of the content control in the Word template.
                const string headerLogoTag = "Ac322HeaderLogo";

                var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(headerLogoTag);

                var blip = blockContainingLogo
                    .Descendants<Drawing>().Single()
                    .Descendants<Blip>().Single();

                var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
                var logoStream = _imsHeaderLogoFileService.GetImsHeaderLogoStream(headerLogo);
                imagePart.FeedData(logoStream);

                blip.Embed = headerDocumentPart.GetIdOfPart(imagePart);

                // Removes placeholder button to insert an image into the content control.
                blockContainingLogo
                    .Descendants<SdtProperties>().Single()
                    .RemoveAllChildren<ShowingPlaceholder>();
            }
        }

        /// <summary>
        /// Sets the AssociatedChangeProposals metadata.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal containing group of change proposals.</param>
        public void SetAssociatedChangeProposals(ChangeProposal parentChangeProposal)
        {
            SetContentControlBlockValue("AssociatedCPs", GetAssociatedCPsContentBlock(parentChangeProposal));
        }

        /// <summary>
        /// Sets the Movements metadata.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get the new value for the metadata from.</param>
        public void SetMovements(ChangeProposal changeProposal)
        {
            SetContentControlBlockValue("Movements", GetMovementsContentBlock(changeProposal));
        }

        /// <summary>
        /// Sets the CoordinatedImplementation metadata.
        /// </summary>
        /// <param name="required">New value for the metadata.</param>
        public void SetCoordinatedImplementation(bool required)
        {
            SetServerProperty("CoordinatedImplementation", required.ToString().ToLower());
            SetContentControlRunValue(
                "CoordinatedImplementationDisplay",
                GetCoordinatedImplementationContentRun(required));
        }

        /// <summary>
        /// Sets the <see cref="ConfigurationItem"/> type.
        /// </summary>
        /// <param name="configurationItem">The <see cref="ConfigurationItem"/> type to use.</param>
        public void SetConfigurationItemType(ConfigurationItem configurationItem)
        {
            var isSponsored = false;
            if (configurationItem != null)
            {
                isSponsored = configurationItem.Sponsored;
            }

            SetContentControlRunValue("ChangeTypeTitle", GetChangeTypeTitleContentBlock(isSponsored));
            SetContentControlRunValue("ChangeTypeNumber", GetChangeTypeNumberContentBlock(isSponsored));
            SetContentControlRunValue("ChangeTypeVersion", GetChangeTypeVersionContentBlock(isSponsored));
        }

        /// <summary>
        /// Update the page count.
        /// </summary>
        public void UpdatePageCount()
        {
            SetContentControlRunValue("TotalPages", GetTotalPagesContentBlock());
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="controlTag">The <see cref="Tag"/> property of the content control to change.</param>
        /// <param name="newContent">The new <see cref="SdtContentRun"/> to use for the content control.</param>
        protected void SetContentControlRunValue(string controlTag, SdtContentRun newContent)
        {
            var sdtRuns = Package.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.FirstOrDefault(
                run => run.SdtProperties.GetFirstChild<Tag>()?.Val.Value == controlTag);
            if (controlRun != null)
            {
                controlRun.SdtContentRun = newContent;
                RemovePlaceholders(controlRun);
            }
        }

        /// <summary>
        /// Sets the value of a content control. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="controlTag">The name of the tag property of the content control to change.</param>
        /// <param name="newContent">The new <see cref="SdtContentBlock"/> to use for the content control.</param>
        protected void SetContentControlBlockValue(string controlTag, SdtContentBlock newContent)
        {
            var sdtBlocks = Package.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.FirstOrDefault(
                block => block.SdtProperties.GetFirstChild<Tag>()?.Val.Value == controlTag);

            // if cannot find by tag, try searching by Alias
            if (controlBlock == null)
            {
                controlBlock = sdtBlocks.FirstOrDefault(
                    block => block.SdtProperties.GetFirstChild<SdtAlias>()?.Val.Value.Replace(" ", string.Empty) == controlTag);
                if (controlBlock != null)
                {
                    controlBlock.SdtProperties.AppendChild(new Tag() { Val = controlTag });
                }
            }

            if (controlBlock != null)
            {
                controlBlock.SdtContentBlock = newContent;
                RemovePlaceholders(controlBlock);
            }
        }

        /// <summary>
        /// Removes any <see cref="ShowingPlaceholder"/> elements from the passed element or its descendants.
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
        /// Generates a formatted document references block.
        /// </summary>
        /// <param name="references">References to generate the block from.</param>
        /// <returns>The formatted document references block.</returns>
        private static SdtContentBlock GenerateDocumentReferencesBlock(IEnumerable<Ac322DocumentReference> references)
        {
            var contentBlock = new SdtContentBlock();

            if (references.Any())
            {
                if (references.Count() > 1)
                {
                    contentBlock.AppendChild(new Paragraph(new Run(new Text("References:"))));

                    foreach (var reference in references.OrderBy(reference => reference.Position))
                    {
                        contentBlock.AppendChild(
                            new Paragraph(
                                new ParagraphProperties(new ParagraphStyleId { Val = "DocumentReferenceList" }),
                                new Run(GetFormattedAc322Reference(reference, false))));
                    }
                }
                else
                {
                    contentBlock.AppendChild(new Paragraph(new Run(GetFormattedAc322Reference(references.First(), true))));
                }
            }
            else
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text(" ")
                {
                    Space = SpaceProcessingModeValues.Preserve
                })));
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets the content block for the Movements section of the document.
        /// </summary>
        /// <param name="changeProposal">Change proposal to get movements from.</param>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private static SdtContentBlock GetMovementsContentBlock(ChangeProposal changeProposal)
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
                return new SdtContentBlock(GetListParagraph(NoneContent));
            }
        }

        /// <summary>
        /// Writes the individual movement lines to a list.
        /// </summary>
        /// <param name="changeProposal">Change proposal containing movements.</param>
        /// <returns>Enumerable of each line for the movements content block.</returns>
        private static IEnumerable<string> WriteMovementsContentBlockLines(ChangeProposal changeProposal)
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
        /// Generates a formatted document annexes / enclosures block.
        /// </summary>
        /// <param name="annexes">Annexes to use in the block.</param>
        /// <param name="enclosures">Enclosures to use in the block.</param>
        /// <returns>The formatted document annexes / enclosures block.</returns>
        private static SdtContentBlock GenerateDocumentAnnexesEnclosuresBlock(
            IEnumerable<Ac322DocumentAnnex> annexes,
            IEnumerable<Ac322DocumentEnclosure> enclosures)
        {
            var contentBlock = new SdtContentBlock();

            if (annexes.Any() || enclosures.Any())
            {
                foreach (var annex in annexes.OrderBy(annex => annex.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(
                                new Text($"Annex {annex.Position}:"),
                                new TabChar(),
                                new Text(annex.AttachedRevision.DocumentName))));
                }

                foreach (var enclosure in enclosures.OrderBy(enclosure => enclosure.Position))
                {
                    contentBlock.AppendChild(
                        new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(
                                new Text($"Enclosure {enclosure.Position}:"),
                                new TabChar(),
                                new Text(enclosure.AttachedRevision.DocumentName))));
                }

                contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text(" ") { Space = SpaceProcessingModeValues.Preserve })));

                if (annexes.Any())
                {
                    var annexLabel = annexes.Count() > 1 ? "Annexes" : "Annex";

                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{annexes.Count()} {annexLabel}"))));
                }

                if (enclosures.Any())
                {
                    var enclosureLabel = enclosures.Count() > 1 ? "Enclosures" : "Enclosure";
                    contentBlock.AppendChild(new Paragraph(
                            new ParagraphProperties(new ParagraphStyleId { Val = "AnnexesandEnclosures" }),
                            new Run(new Text($"{enclosures.Count()} {enclosureLabel}"))));
                }
            }
            else
            {
                contentBlock.AppendChild(new Paragraph(new Run(new Text(" ")
                {
                    Space = SpaceProcessingModeValues.Preserve
                })));
            }

            return contentBlock;
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the document.
        /// </summary>
        /// <param name="parentChangeProposal">Change proposal that belongs to a Multi Document group.</param>
        /// <returns><see cref="SdtContentBlock"/> containing Movements.</returns>
        private static SdtContentBlock GetAssociatedCPsContentBlock(ChangeProposal parentChangeProposal)
        {
            var contentBlock = new SdtContentBlock();

            if (parentChangeProposal.ChangeProposalGroup == null
                || !parentChangeProposal.ChangeProposalGroup.ChangeProposals.Any())
            {
                contentBlock.AppendChild(GetListParagraph(NoneContent));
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
        private static Paragraph GetListParagraph(string content)
        {
            const string wordStyleCpListParagraph = "CPListParagraph";

            var paragraph = new Paragraph(new Run(new Text(content)));
            paragraph.PrependChild(new ParagraphProperties(new ParagraphStyleId { Val = wordStyleCpListParagraph }));

            return paragraph;
        }

        /// <summary>
        /// Gets the content run for the coordinated implementation section of the document.
        /// </summary>
        /// <param name="required">Whether coordinated implementation is required.</param>
        /// <returns><see cref="SdtContentRun"/> containing coordinated implementation requirement.</returns>
        private static SdtContentRun GetCoordinatedImplementationContentRun(bool required)
        {
            return new SdtContentRun(new Run(new Text(GetCoordinatedImplementationDisplayText(required))));
        }

        /// <summary>
        /// Gets the string to show on the document for coordinated implementation.
        /// </summary>
        /// <param name="required">Whether coordinated implementation is required.</param>
        /// <returns>Display text for coordinated implementation.</returns>
        private static string GetCoordinatedImplementationDisplayText(bool required)
        {
            const string cirRequired = "Required.";
            const string cirNotRequired = "Not required.";

            return required ? cirRequired : cirNotRequired;
        }

        /// <summary>
        /// Gets an AC/322 reference text.
        /// </summary>
        /// <param name="reference">The AC/322 Reference.</param>
        /// <param name="isSoleReference">Whether this is the sole reference.</param>
        /// <returns>SdtContentRun.</returns>
        private static Text GetFormattedAc322Reference(Ac322DocumentReference reference, bool isSoleReference)
        {
            Text text;
            var soleReference = (isSoleReference) ? "Reference: " : string.Empty;

            if (reference.AttachedRevision.Document.Type.Name == "AC/322")
            {
                text = new Text($"{soleReference}{reference.AttachedRevision.DocumentNumber}, {reference.AttachedRevision.Document.Title}, {reference.AttachedRevision.ApprovedDate.Value.ToString("dd MMM yyyy")}");
            }
            else
            {
                text = new Text($"{soleReference}{reference.AttachedRevision.DocumentName}, {reference.AttachedRevision.ApprovedDate.Value.ToString("dd MMM yyyy")}");
            }

            return text;
        }

        /// <summary>
        /// Gets the content block for the Associated CPs section of the document.
        /// </summary>
        /// <returns>SdtContentBlock containing Movements.</returns>
        private SdtContentRun GetTotalPagesContentBlock()
        {
            return new SdtContentRun(new Run(new Text(
                Package.ExtendedFilePropertiesPart.Properties.Pages.Text)));
        }

        /// <summary>
        /// Gets the content block for the change type title.
        /// </summary>
        /// <param name="isSponsored">Whether the associated configuration item is sponsored.</param>
        /// <returns>SdtContentRun.</returns>
        private SdtContentRun GetChangeTypeTitleContentBlock(bool isSponsored)
        {
            return new SdtContentRun(new Run(new Text(
                isSponsored ? "CHANGE REQUEST" : "CHANGE PROPOSAL")));
        }

        /// <summary>
        /// Gets the content block for the change type number.
        /// </summary>
        /// <param name="isSponsored">Whether the associated configuration item is sponsored.</param>
        /// <returns>SdtContentRun.</returns>
        private SdtContentRun GetChangeTypeNumberContentBlock(bool isSponsored)
        {
            return new SdtContentRun(new Run(new DocumentFormat.OpenXml.Wordprocessing.RunProperties { Bold = new Bold { Val = true } }, new Text(
                isSponsored ? "CR NUMBER" : "CP NUMBER")));
        }

        /// <summary>
        /// Gets the content block for the change type version.
        /// </summary>
        /// <param name="isSponsored">Whether the associated configuration item is sponsored.</param>
        /// <returns>SdtContentRun.</returns>
        private SdtContentRun GetChangeTypeVersionContentBlock(bool isSponsored)
        {
            return new SdtContentRun(new Run(new DocumentFormat.OpenXml.Wordprocessing.RunProperties { Bold = new Bold { Val = true } }, new Text(
                isSponsored ? "SPONSORED ITEM VERSION" : "CONFIGURATION ITEM VERSION")));
        }
    }
}
