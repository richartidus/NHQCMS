using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentMerging
{
    /// <summary>
    /// Prepares a <see cref="WordprocessingDocument"/> to be used as an attachment to an AC/322 document.
    /// </summary>
    /// <typeparam name="TAc322DocumentAttachment">Type of <see cref="Ac322DocumentAttachment"/>.</typeparam>
    internal class WordprocessingDocumentAttachmentPreparer<TAc322DocumentAttachment>
        where TAc322DocumentAttachment : Ac322DocumentAttachment
    {
        /// <summary>
        /// <see cref="WordprocessingDocument"/> that has been opened as part of <see cref="Prepare"/>.
        /// </summary>
        private WordprocessingDocument _wordprocessingDocument;

        /// <summary>
        /// <see cref="Ac322DocumentAttachment"/> being prepared.
        /// </summary>
        private TAc322DocumentAttachment _ac322DocumentAttachment;

        /// <summary>
        /// Position of the attachment among all attachments for the AC/322 document.
        /// </summary>
        private uint _attachmentPosition;

        /// <summary>
        /// Gets the <see cref="Document"/> property of <see cref="_wordprocessingDocument"/>.
        /// </summary>
        private DocumentFormat.OpenXml.Wordprocessing.Document Document
        {
            get { return _wordprocessingDocument.MainDocumentPart.Document; }
        }

        /// <summary>
        /// Prepare a <see cref="WordprocessingDocument"/> to be used as an attachment to an AC/322 document.
        /// </summary>
        /// <param name="stream"><see cref="Stream"/> containing <see cref="WordprocessingDocument"/>.</param>
        /// <param name="attachment">
        /// <see cref="Ac322DocumentAttachment"/> being prepared. Used for metadata in header / footer.
        /// </param>
        /// <param name="attachmentPosition">
        /// The position of the attachment among all attachments for the document.
        /// </param>
        /// <returns><see cref="Stream"/> to be merged with an AC/322 document.</returns>
        public MemoryStream Prepare(MemoryStream stream, TAc322DocumentAttachment attachment, uint attachmentPosition)
        {
            _wordprocessingDocument = WordprocessingDocument.Open(stream, true);
            _ac322DocumentAttachment = attachment;
            _attachmentPosition = attachmentPosition;

            UpdatePageNumbers();
            ConvertContentControlsToText();
            DifferentiateStyleNames();

            // Only remove the footer if the attachment type is Enclosure.
            if (_ac322DocumentAttachment.GetType().BaseType == typeof(Ac322DocumentEnclosure))
            {
                AddEnclosureHeader();
                RemoveFooters();
            }
            else
            {
                RemoveHeadersAndFooters();
                AddHeader();

            }

            AddFooter();
            AddInitialSectionBreak();

            _wordprocessingDocument.Close();

            return stream;
        }

        /// <summary>
        /// Removes any existing page number resets, and adds a reset to the first section of the attachment.
        /// </summary>
        /// <remarks>This ensures that each attachment restarts it's page numbering at 1.</remarks>
        private void UpdatePageNumbers()
        {
            // Remove any existing page number resets.
            var existingPageNumbers = _wordprocessingDocument.MainDocumentPart.Document.Descendants<PageNumberType>();
            foreach (var existingPageNumber in existingPageNumbers.ToList())
            {
                existingPageNumber.Remove();
            }

            // Update the first section to reset the page number to 1.
            var firstSection = _wordprocessingDocument.MainDocumentPart.Document.Descendants<SectionProperties>().First();
            firstSection.Append(new PageNumberType { Start = 1 });
        }

        /// <summary>
        /// Replaces content controls with static text.
        /// </summary>
        /// <remarks>
        /// This is required to prevent metadata from the parent AC/322 document changing fields in the attachment.
        /// </remarks>
        private void ConvertContentControlsToText()
        {
            // Find all sdt elements. Not using OpenXML types because there are 3 different types of sdt elements that
            // all serailize to <w:sdt>, so find by local name instead.
            var structuredDocumentTags = _wordprocessingDocument
                .MainDocumentPart
                .Document
                .Body
                .Descendants()
                .Where(xmlDescendant => xmlDescendant.LocalName == "sdt");

            // Need to iterate over ToList because original enumerable will have elements removed from it.
            foreach (var structuredDocumentTag in structuredDocumentTags.ToList())
            {
                // Get the tag content elements (this is the text that is actually shown in the content control).
                var tagContents = structuredDocumentTag
                    .Descendants()
                    .Single(descendantTag => descendantTag.LocalName == "sdtContent");

                // Move the text out of the content control.
                foreach (var tagContent in tagContents)
                {
                    structuredDocumentTag.InsertBeforeSelf(tagContent.CloneNode(true));
                }

                // Delete the content control.
                structuredDocumentTag.Remove();
            }
        }

        /// <summary>
        /// Removes headers and footers from <see cref="_wordprocessingDocument"/>.
        /// </summary>
        /// <remarks>Remove headers and footers since they will be replaced by the AC/322 documents headers.</remarks>
        private void RemoveHeadersAndFooters()
        {
            // Delete all header and footer parts.
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.HeaderParts);
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.FooterParts);

            // Remove all references to the deleted headers.
            foreach (var headerReference in Document.Descendants<HeaderReference>().ToList())
            {
                headerReference.Remove();
            }

            // Remove all references to the deleted footers.
            foreach (var footerReference in Document.Descendants<FooterReference>().ToList())
            {
                footerReference.Remove();
            }
        }

        /// <summary>
        /// Removes the footer from the <see cref="_wordprocessingDocument"/>.
        /// </summary>
        /// <remarks>Remove the footer for enclosure attachments as they will be replaced by the AC/322 document footers.</remarks>
        private void RemoveFooters()
        {
            // Delete all footer parts of the document.
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.FooterParts);

            // Remove all references to the deleted footers.
            foreach (var footerReference in Document.Descendants<FooterReference>().ToList())
            {
                footerReference.Remove();
            }
        }

        /// <summary>
        /// Changes style names to be unique to prevent conflicts with styles in other attachments.
        /// </summary>
        private void DifferentiateStyleNames()
        {
            var allStyles = _wordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>();

            foreach (var style in allStyles)
            {
                // Generate a unique ID for the style.
                var newStyleId = $"style_{Guid.NewGuid()}";

                // Update inheriting styles to use new ID.
                foreach (var inheritingStyle in allStyles.GetBasedOn(style))
                {
                    inheritingStyle.BasedOn.Val = newStyleId;
                }

                // Update paragraphs to use new ID.
                UpdateParagraphStyles(style.StyleId, newStyleId);

                // Remove default flag to prevent conflicts with other documents.
                if (style.IsDefaultParagraphStyle())
                {
                    style.Default = false;

                    // Paragraphs with no style need to be updated since there is no longer a default style.
                    UpdateUnstyledParagraphs(newStyleId);
                }

                // Update style itself to use new ID.
                style.StyleId = newStyleId;

                // Update style name to be unique if it has one.
                if (style.StyleName != null)
                {
                    style.StyleName = new StyleName { Val = $"Attachment Style {Guid.NewGuid()}" };
                }
            }
        }

        /// <summary>
        /// Updates existing <see cref="ParagraphStyleId"/> elements to use a different ID.
        /// </summary>
        /// <param name="currentStyleId">Current ID of the style being changed.</param>
        /// <param name="newStyleId">New ID of the style being changed.</param>
        private void UpdateParagraphStyles(string currentStyleId, string newStyleId)
        {
            var elementsUsingStyle = Document
                .Descendants<ParagraphStyleId>()
                .Where(element => element.Val == currentStyleId);

            foreach (var elementUsingStyle in elementsUsingStyle)
            {
                elementUsingStyle.Val = newStyleId;
            }
        }

        /// <summary>
        /// Updates <see cref="Paragraph"/> elements that currently have no style to have a style.
        /// </summary>
        /// <param name="styleId">ID of the <see cref="Style"/> to apply to paragraphs with no style.</param>
        private void UpdateUnstyledParagraphs(string styleId)
        {
            foreach (var unstyledParagraph in Document.Descendants<Paragraph>().GetUnstyled())
            {
                // Ensure properties exist to put the new style in.
                if (unstyledParagraph.ParagraphProperties == null)
                {
                    unstyledParagraph.ParagraphProperties = new ParagraphProperties();
                }

                // Sets the paragraph style.
                unstyledParagraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = styleId };
            }
        }

        /// <summary>
        /// Adds the attachment header to the attachment.
        /// </summary>
        /// <remarks>Must be called after (via <see cref="RemoveHeadersAndFooters"/>).</remarks>
        private void AddHeader()
        {
            // Create the new header and append each paragraph line to it.
            var header = new Header();
            header.Append(
                GetHeaderParagraphClassification(),
                GetHeaderParagraphReleasability(),
                GetHeaderParagraphDocumentNumber());

            // Creates a new header for the first page.
            var firstPageHeader = new Header();
            firstPageHeader.Append(
                GetHeaderParagraphClassification(),
                GetHeaderParagraphReleasability(),
                GetHeaderParagraphDocumentAttachmentType());

            // Create the header part in the document and assign the header to it.
            var headerPart = _wordprocessingDocument.MainDocumentPart.AddNewPart<HeaderPart>();
            headerPart.Header = header;
            var firstPageHeaderPart = _wordprocessingDocument.MainDocumentPart.AddNewPart<HeaderPart>();
            firstPageHeaderPart.Header = firstPageHeader;

            // Get the ID of the header part and reference it from each section in the document.
            var headerPartId = _wordprocessingDocument.MainDocumentPart.GetIdOfPart(headerPart);
            var firstPageHeaderPartId = _wordprocessingDocument.MainDocumentPart.GetIdOfPart(firstPageHeaderPart);
            foreach (var sectionProperty in _wordprocessingDocument.MainDocumentPart.Document.Body.Descendants<SectionProperties>())
            {
                sectionProperty.Append(new HeaderReference() { Id = firstPageHeaderPartId, Type = HeaderFooterValues.First });
                sectionProperty.Append(new HeaderReference() { Id = headerPartId, Type = HeaderFooterValues.Default });
            }
        }

        /// <summary>
        /// Adds the enclosure header.
        /// </summary>
        /// <remarks>For enclosure text and number only.</remarks>
        private void AddEnclosureHeader()
        {
            // Create the new header.
            var header = new Header();
            header.Append(GetHeaderParagraphDocumentAttachmentType());

            // Create the header part in the document and assign the header to it.
            var headerPart = _wordprocessingDocument.MainDocumentPart.AddNewPart<HeaderPart>();
            headerPart.Header = header;

            // Get the ID of the header part and reference it from each section in the document.
            var headerPartId = _wordprocessingDocument.MainDocumentPart.GetIdOfPart(headerPart);
            foreach (var sectionProperty in _wordprocessingDocument.MainDocumentPart.Document.Body.Descendants<SectionProperties>())
            {
                sectionProperty.InsertAt(new HeaderReference() { Id = headerPartId, Type = HeaderFooterValues.First }, 0);
            }
        }

        /// <summary>
        /// Gets the classification <see cref="Paragraph"/> line for the header.
        /// </summary>
        /// <returns>Classification <see cref="Paragraph"/> to be used in header.</returns>
        private Paragraph GetHeaderParagraphClassification()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "28" },
                        new FontSizeComplexScript { Val = "28" },
                        new Caps(),
                        new Bold()),
                    new Text(_ac322DocumentAttachment.AttachedRevision.Classification.Name)));
        }

        /// <summary>
        /// Gets the releasability <see cref="Paragraph"/> line for the header.
        /// </summary>
        /// <returns>Releasability <see cref="Paragraph"/> to be used in header.</returns>
        private Paragraph GetHeaderParagraphReleasability()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new Text(_ac322DocumentAttachment.AttachedRevision.Releasability.Name)));
        }

        /// <summary>
        /// Gets the document number <see cref="Paragraph"/> line for the header.
        /// </summary>
        /// <returns>Document number <see cref="Paragraph"/> to be used in header.</returns>
        private Paragraph GetHeaderParagraphDocumentNumber()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Right }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new Text($"{GetHeaderDocumentType()} {_ac322DocumentAttachment.Position}")),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new Break(),
                    new Text(_ac322DocumentAttachment.Ac322Document.DocumentNumber)));
        }

        /// <summary>
        /// Gets the enclosure <see cref="Paragraph"/> line for the header.
        /// </summary>
        /// <returns>The enclosure <see cref="Paragraph"/> line for the header.</returns>
        private Paragraph GetHeaderParagraphDocumentAttachmentType()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Right }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new Text($"{GetHeaderDocumentType()} {_ac322DocumentAttachment.Position}")));
        }

        /// <summary>
        /// Adds the attachment footer to the attachment.
        /// </summary>
        /// <remarks>Must be called after (via <see cref="RemoveHeadersAndFooters"/>).</remarks>
        private void AddFooter()
        {
            // Create the new footer and append each paragraph line to it.
            var footer = new Footer();
            footer.Append(
                GetFooterParagraphClassification(),
                GetFooterParagraphPageNumber());

            // Create the footer part in the document and assign the footer to it.
            var footerPart = _wordprocessingDocument.MainDocumentPart.AddNewPart<FooterPart>();
            footerPart.Footer = footer;

            // Get the ID of the footer part and reference it from each section in the document.
            var footerPartId = _wordprocessingDocument.MainDocumentPart.GetIdOfPart(footerPart);
            foreach (var sectionProperty in _wordprocessingDocument.MainDocumentPart.Document.Body.Descendants<SectionProperties>())
            {
                sectionProperty.Append(new FooterReference() { Id = footerPartId, Type = HeaderFooterValues.Default });
            }
        }

        /// <summary>
        /// Gets the classification <see cref="Paragraph"/> line for the footer.
        /// </summary>
        /// <returns>Classification <see cref="Paragraph"/> to be used in footer.</returns>
        private Paragraph GetFooterParagraphClassification()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" },
                        new Caps()),
                    new Text(_ac322DocumentAttachment.AttachedRevision.Classification.Name)));
        }

        /// <summary>
        /// Gets the page number <see cref="Paragraph"/> line for the footer.
        /// </summary>
        /// <returns>Page number <see cref="Paragraph"/> to be used in footer.</returns>
        private Paragraph GetFooterParagraphPageNumber()
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "0" },
                    new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new Text($"{_attachmentPosition.ToString()}-")),
                new Run(
                    new FieldChar { FieldCharType = FieldCharValues.Begin }),
                new Run(
                    new RunProperties(
                        new RunFonts { Ascii = "Arial", HighAnsi = "Arial", ComplexScript = "Arial" },
                        new FontSize { Val = "24" },
                        new FontSizeComplexScript { Val = "24" }),
                    new FieldCode(" PAGE   \\* MERGEFORMAT ")),
                new Run(
                    new FieldChar { FieldCharType = FieldCharValues.End }));
        }

        /// <summary>
        /// Adds a section break (new page) to the start of the document.
        /// </summary>
        /// <remarks>
        /// This causes the attachment to start on a new page when merged with the main <see cref="Ac322Document"/>.
        /// Section break is required to re-start page numbering at 1.
        /// </remarks>
        private void AddInitialSectionBreak()
        {
            Document.Body.First().InsertBeforeSelf(GetSectionPageBreakParagraph());
        }

        /// <summary>
        /// Creates a new paragraph containing a section break on a new page.
        /// </summary>
        /// <returns>New paragraph containing a section break on a new page.</returns>
        private Paragraph GetSectionPageBreakParagraph()
        {
            // Get page size of the first document section. Size of the new break section must be the same otherwise a
            // blank page will be inserted.
            var firstSectionPageSize = Document.Body.Descendants<SectionProperties>().First().Descendants<PageSize>().Single();

            return new Paragraph(
                new ParagraphProperties(
                    new SectionProperties(
                        new SectionType { Val = SectionMarkValues.Continuous }),
                        firstSectionPageSize.CloneNode(false),
                new Run(
                    // TODO: Use a page section break, instead of using a Continuous section and a standard page break.
                    new Break() { Type = BreakValues.Page })));
        }

        /// <summary>
        /// Gets the text to use as the document type in the header.
        /// </summary>
        /// <returns>String to use for document type.</returns>
        private string GetHeaderDocumentType()
        {
            var documentType = default(string);

            if (_ac322DocumentAttachment.GetType().BaseType == typeof(Ac322DocumentAnnex))
            {
                documentType = "ANNEX";
            }
            else if (_ac322DocumentAttachment.GetType().BaseType == typeof(Ac322DocumentEnclosure))
            {
                documentType = "ENCLOSURE";
            }
            else
            {
                throw new NotImplementedException(
                    $"Document type {_ac322DocumentAttachment.GetType()} not implemented.");
            }

            return documentType;
        }
    }
}
