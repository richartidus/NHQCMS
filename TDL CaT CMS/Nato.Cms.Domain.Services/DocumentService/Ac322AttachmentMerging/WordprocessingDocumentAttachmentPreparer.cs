using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Vml.Wordprocessing;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Path = DocumentFormat.OpenXml.Vml.Path;
using Picture = DocumentFormat.OpenXml.Drawing.Picture;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using RunProperties = DocumentFormat.OpenXml.Drawing.RunProperties;
using Shape = DocumentFormat.OpenXml.Vml.Shape;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;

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

            // Add a text box if its an enclosure for the enclosure number
            if (_ac322DocumentAttachment.GetType().BaseType == typeof(Ac322DocumentEnclosure))
            {
                AddEnclosureText();
            }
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
        private void AddEnclosureText()
        {
            Run run1 = new Run();
            RunProperties runProperties1 = new RunProperties();
            // Create paragraph to go into textbox
            Paragraph paragraph2 = new Paragraph() { RsidParagraphAddition = "00552716", RsidParagraphProperties = "00552716", RsidRunAdditionDefault = "00552716", ParagraphId = "52FA705E", TextId = "77777777" };
            ParagraphProperties paragraphProperties2 = new ParagraphProperties();
            Justification justification2 = new Justification() { Val = JustificationValues.Right };

            paragraphProperties2.Append(justification2);
            paragraph2.Append(paragraphProperties2);
            paragraph2.Append(GetHeaderParagraphDocumentAttachmentType());

            // Define shape type along with border properties
            Picture picture1 = new Picture();

            Shapetype shapetype1 = new Shapetype() { Id = "_x0000_t202", CoordinateSize = "21600,21600", OptionalNumber = 202, EdgePath = "m,l,21600r21600,l21600,xe" };
            shapetype1.SetAttribute(new OpenXmlAttribute("w14", "anchorId", "http://schemas.microsoft.com/office/word/2010/wordml", "113A2264"));
            Stroke stroke1 = new Stroke() { JoinStyle = StrokeJoinStyleValues.Miter };
            Path path1 = new Path() { AllowGradientShape = true, ConnectionPointType = ConnectValues.Rectangle };

            shapetype1.Append(stroke1);
            shapetype1.Append(path1);


            // Shape for textbox
            Shape shape1 = new Shape() { Id = "Text Box 2", Style = "position:absolute;left:0;text-align:left;margin-left:36.45pt;margin-top:-21.6pt;width:87.65pt;height:20.05pt;z-index:251660288;visibility:visible;mso-wrap-style:square;mso-width-percent:0;mso-height-percent:0;mso-wrap-distance-left:9pt;mso-wrap-distance-top:3.6pt;mso-wrap-distance-right:9pt;mso-wrap-distance-bottom:3.6pt;mso-position-horizontal:right;mso-position-horizontal-relative:margin;mso-position-vertical:absolute;mso-position-vertical-relative:text;mso-width-percent:0;mso-height-percent:0;mso-width-relative:margin;mso-height-relative:margin;v-text-anchor:top", OptionalString = "_x0000_s1026", Type = "#_x0000_t202", EncodedPackage = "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\n" };

            // Add to texbox
            TextBox textBox1 = new TextBox();
            TextBoxContent textBoxContent2 = new TextBoxContent();
            textBoxContent2.Append(paragraph2);
            textBox1.Append(textBoxContent2);

            // Text wrap around text box
            TextWrap textWrap1 = new TextWrap() { AnchorX = DocumentFormat.OpenXml.Vml.Wordprocessing.HorizontalAnchorValues.Margin };

            // Cascade up adding to eachother
            shape1.Append(textBox1);
            shape1.Append(textWrap1);

            picture1.Append(shapetype1);
            picture1.Append(shape1);

            run1.Append(runProperties1);

            foreach (var sectionProperty in _wordprocessingDocument.MainDocumentPart.Document.Body.Descendants<SectionProperties>())
            {
                sectionProperty.InsertAt(run1, 1);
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
