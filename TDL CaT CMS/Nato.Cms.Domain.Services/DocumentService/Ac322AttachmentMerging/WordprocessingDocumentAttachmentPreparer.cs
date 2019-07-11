using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Break = DocumentFormat.OpenXml.Wordprocessing.Break;
using DrawingXML = DocumentFormat.OpenXml.Drawing;
using DrawingShape = DocumentFormat.OpenXml.Office2010.Word.DrawingShape;
using DrawingWProcessing = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using Office = DocumentFormat.OpenXml.Vml.Office;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;
using WordDrawing = DocumentFormat.OpenXml.Office2010.Word.Drawing;
using VMLWordProcessing = DocumentFormat.OpenXml.Vml.Wordprocessing;
using Path = DocumentFormat.OpenXml.Vml.Path;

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
                _wordprocessingDocument.MainDocumentPart.Document.Body.InsertAt(GenerateEnclosureTextBox(), 1);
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

        /// <summary>
        /// Generated code for creating a textbox with the enclosure number written in
        /// </summary>
        /// <returns> Auto-generated paragraph for the enlcosure number text box</returns>
        private Paragraph GenerateEnclosureTextBox()
        {
            Paragraph paragraph1 = new Paragraph() { RsidParagraphMarkRevision = "003E5974", RsidParagraphAddition = "00F4210A", RsidParagraphProperties = "00D22F14", RsidRunAdditionDefault = "00DF7DCF", ParagraphId = "2C8C990C", TextId = "772FB140" };

            ParagraphProperties paragraphProperties1 = new ParagraphProperties();
            ParagraphStyleId paragraphStyleId1 = new ParagraphStyleId() { Val = "DateDocumentType" };

            Tabs tabs1 = new Tabs();
            TabStop tabStop1 = new TabStop() { Val = TabStopValues.Right, Position = 9638 };

            tabs1.Append(tabStop1);

            ParagraphMarkRunProperties paragraphMarkRunProperties1 = new ParagraphMarkRunProperties();
            Languages languages1 = new Languages() { Val = "fr-FR" };

            paragraphMarkRunProperties1.Append(languages1);

            paragraphProperties1.Append(paragraphStyleId1);
            paragraphProperties1.Append(tabs1);
            paragraphProperties1.Append(paragraphMarkRunProperties1);

            Run run1 = new Run();

            RunProperties runProperties1 = new RunProperties();
            NoProof noProof1 = new NoProof();

            runProperties1.Append(noProof1);

            AlternateContent alternateContent1 = new AlternateContent();

            AlternateContentChoice alternateContentChoice1 = new AlternateContentChoice() { Requires = "wps" };

            Drawing drawing1 = new Drawing();

            DrawingWProcessing.Anchor anchor1 = new DrawingWProcessing.Anchor() { DistanceFromTop = (UInt32Value)45720U, DistanceFromBottom = (UInt32Value)45720U, DistanceFromLeft = (UInt32Value)114300U, DistanceFromRight = (UInt32Value)114300U, SimplePos = false, RelativeHeight = (UInt32Value)251659264U, BehindDoc = false, Locked = false, LayoutInCell = true, AllowOverlap = true, EditId = "0BCED222", AnchorId = "4E69D252" };
            DrawingWProcessing.SimplePosition simplePosition1 = new DrawingWProcessing.SimplePosition() { X = 0L, Y = 0L };

            DrawingWProcessing.HorizontalPosition horizontalPosition1 = new DrawingWProcessing.HorizontalPosition() { RelativeFrom = DrawingWProcessing.HorizontalRelativePositionValues.Margin };
            DrawingWProcessing.PositionOffset positionOffset1 = new DrawingWProcessing.PositionOffset();
            positionOffset1.Text = "4787845";

            horizontalPosition1.Append(positionOffset1);

            DrawingWProcessing.VerticalPosition verticalPosition1 = new DrawingWProcessing.VerticalPosition() { RelativeFrom = DrawingWProcessing.VerticalRelativePositionValues.Paragraph };
            DrawingWProcessing.PositionOffset positionOffset2 = new DrawingWProcessing.PositionOffset();
            positionOffset2.Text = "-599081";

            verticalPosition1.Append(positionOffset2);
            DrawingWProcessing.Extent extent1 = new DrawingWProcessing.Extent() { Cx = 1327868L, Cy = 270345L };
            DrawingWProcessing.EffectExtent effectExtent1 = new DrawingWProcessing.EffectExtent() { LeftEdge = 0L, TopEdge = 0L, RightEdge = 5715L, BottomEdge = 0L };
            DrawingWProcessing.WrapNone wrapNone1 = new DrawingWProcessing.WrapNone();
            DrawingWProcessing.DocProperties docProperties1 = new DrawingWProcessing.DocProperties() { Id = (UInt32Value)217U, Name = "Text Box 2" };

            DrawingWProcessing.NonVisualGraphicFrameDrawingProperties nonVisualGraphicFrameDrawingProperties1 = new DrawingWProcessing.NonVisualGraphicFrameDrawingProperties();

            DrawingXML.GraphicFrameLocks graphicFrameLocks1 = new DrawingXML.GraphicFrameLocks();
            graphicFrameLocks1.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");

            nonVisualGraphicFrameDrawingProperties1.Append(graphicFrameLocks1);

            DrawingXML.Graphic graphic1 = new DrawingXML.Graphic();
            graphic1.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");

            DrawingXML.GraphicData graphicData1 = new DrawingXML.GraphicData() { Uri = "http://schemas.microsoft.com/office/word/2010/wordprocessingShape" };

            DrawingShape.WordprocessingShape wordprocessingShape1 = new DrawingShape.WordprocessingShape();

            DrawingShape.NonVisualDrawingShapeProperties nonVisualDrawingShapeProperties1 = new DrawingShape.NonVisualDrawingShapeProperties() { TextBox = true };
            DrawingXML.ShapeLocks shapeLocks1 = new DrawingXML.ShapeLocks() { NoChangeArrowheads = true };

            nonVisualDrawingShapeProperties1.Append(shapeLocks1);

            DrawingShape.ShapeProperties shapeProperties1 = new DrawingShape.ShapeProperties() { BlackWhiteMode = DrawingXML.BlackWhiteModeValues.Auto };

            DrawingXML.Transform2D transform2D1 = new DrawingXML.Transform2D();
            DrawingXML.Offset offset1 = new DrawingXML.Offset() { X = 0L, Y = 0L };
            DrawingXML.Extents extents1 = new DrawingXML.Extents() { Cx = 1327868L, Cy = 270345L };

            transform2D1.Append(offset1);
            transform2D1.Append(extents1);

            DrawingXML.PresetGeometry presetGeometry1 = new DrawingXML.PresetGeometry() { Preset = DrawingXML.ShapeTypeValues.Rectangle };
            DrawingXML.AdjustValueList adjustValueList1 = new DrawingXML.AdjustValueList();

            presetGeometry1.Append(adjustValueList1);

            DrawingXML.SolidFill solidFill1 = new DrawingXML.SolidFill();
            DrawingXML.RgbColorModelHex rgbColorModelHex1 = new DrawingXML.RgbColorModelHex() { Val = "FFFFFF" };

            solidFill1.Append(rgbColorModelHex1);

            DrawingXML.Outline outline1 = new DrawingXML.Outline() { Width = 9525 };
            DrawingXML.NoFill noFill1 = new DrawingXML.NoFill();
            DrawingXML.Miter miter1 = new DrawingXML.Miter() { Limit = 800000 };
            DrawingXML.HeadEnd headEnd1 = new DrawingXML.HeadEnd();
            DrawingXML.TailEnd tailEnd1 = new DrawingXML.TailEnd();

            outline1.Append(noFill1);
            outline1.Append(miter1);
            outline1.Append(headEnd1);
            outline1.Append(tailEnd1);

            shapeProperties1.Append(transform2D1);
            shapeProperties1.Append(presetGeometry1);
            shapeProperties1.Append(solidFill1);
            shapeProperties1.Append(outline1);

            DrawingShape.TextBoxInfo2 textBoxInfo21 = new DrawingShape.TextBoxInfo2();

            TextBoxContent textBoxContent1 = new TextBoxContent();

            Paragraph paragraph2 = new Paragraph() { RsidParagraphAddition = "00DF7DCF", RsidParagraphProperties = "00DF7DCF", RsidRunAdditionDefault = "00DF7DCF", ParagraphId = "7DC6583C", TextId = "756111D6" };

            ParagraphProperties paragraphProperties2 = new ParagraphProperties();
            SpacingBetweenLines spacingBetweenLines1 = new SpacingBetweenLines() { After = "0" };
            Justification justification1 = new Justification() { Val = JustificationValues.Right };

            paragraphProperties2.Append(spacingBetweenLines1);
            paragraphProperties2.Append(justification1);

            Run run2 = new Run();
            Text text1 = new Text();
            text1.Text = $"{GetHeaderDocumentType()} {_ac322DocumentAttachment.Position}";

            run2.Append(text1);

            paragraph2.Append(paragraphProperties2);
            paragraph2.Append(run2);

            textBoxContent1.Append(paragraph2);

            textBoxInfo21.Append(textBoxContent1);

            DrawingShape.TextBodyProperties textBodyProperties1 = new DrawingShape.TextBodyProperties() { Rotation = 0, Vertical = DrawingXML.TextVerticalValues.Horizontal, Wrap = DrawingXML.TextWrappingValues.Square, LeftInset = 91440, TopInset = 45720, RightInset = 91440, BottomInset = 45720, Anchor = DrawingXML.TextAnchoringTypeValues.Top, AnchorCenter = false };
            DrawingXML.NoAutoFit noAutoFit1 = new DrawingXML.NoAutoFit();

            textBodyProperties1.Append(noAutoFit1);

            wordprocessingShape1.Append(nonVisualDrawingShapeProperties1);
            wordprocessingShape1.Append(shapeProperties1);
            wordprocessingShape1.Append(textBoxInfo21);
            wordprocessingShape1.Append(textBodyProperties1);

            graphicData1.Append(wordprocessingShape1);

            graphic1.Append(graphicData1);

            WordDrawing.RelativeWidth relativeWidth1 = new WordDrawing.RelativeWidth() { ObjectId = WordDrawing.SizeRelativeHorizontallyValues.Margin };
            WordDrawing.PercentageWidth percentageWidth1 = new WordDrawing.PercentageWidth();
            percentageWidth1.Text = "0";

            relativeWidth1.Append(percentageWidth1);

            WordDrawing.RelativeHeight relativeHeight1 = new WordDrawing.RelativeHeight() { RelativeFrom = WordDrawing.SizeRelativeVerticallyValues.Margin };
            WordDrawing.PercentageHeight percentageHeight1 = new WordDrawing.PercentageHeight();
            percentageHeight1.Text = "0";

            relativeHeight1.Append(percentageHeight1);

            anchor1.Append(simplePosition1);
            anchor1.Append(horizontalPosition1);
            anchor1.Append(verticalPosition1);
            anchor1.Append(extent1);
            anchor1.Append(effectExtent1);
            anchor1.Append(wrapNone1);
            anchor1.Append(docProperties1);
            anchor1.Append(nonVisualGraphicFrameDrawingProperties1);
            anchor1.Append(graphic1);
            anchor1.Append(relativeWidth1);
            anchor1.Append(relativeHeight1);

            drawing1.Append(anchor1);

            alternateContentChoice1.Append(drawing1);

            AlternateContentFallback alternateContentFallback1 = new AlternateContentFallback();

            Picture picture1 = new Picture();

            Shapetype shapetype1 = new Shapetype() { Id = "_x0000_t202", CoordinateSize = "21600,21600", OptionalNumber = 202, EdgePath = "m,l,21600r21600,l21600,xe" };
            shapetype1.SetAttribute(new OpenXmlAttribute("w14", "anchorId", "http://schemas.microsoft.com/office/word/2010/wordml", "4E69D252"));
            Stroke stroke1 = new Stroke() { JoinStyle = StrokeJoinStyleValues.Miter };
            Path path1 = new Path() { AllowGradientShape = true, ConnectionPointType = Office.ConnectValues.Rectangle };

            shapetype1.Append(stroke1);
            shapetype1.Append(path1);

            Shape shape1 = new Shape() { Id = "Text Box 2", Style = "position:absolute;margin-left:377pt;margin-top:-47.15pt;width:104.55pt;height:21.3pt;z-index:251659264;visibility:visible;mso-wrap-style:square;mso-width-percent:0;mso-height-percent:0;mso-wrap-distance-left:9pt;mso-wrap-distance-top:3.6pt;mso-wrap-distance-right:9pt;mso-wrap-distance-bottom:3.6pt;mso-position-horizontal:absolute;mso-position-horizontal-relative:margin;mso-position-vertical:absolute;mso-position-vertical-relative:text;mso-width-percent:0;mso-height-percent:0;mso-width-relative:margin;mso-height-relative:margin;v-text-anchor:top", OptionalString = "_x0000_s1026", Stroked = false, Type = "#_x0000_t202", EncodedPackage = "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\ncmV2LnhtbFBLBQYAAAAABAAEAPMAAACJBQAAAAA=\n" };

            TextBox textBox1 = new TextBox();

            TextBoxContent textBoxContent2 = new TextBoxContent();

            Paragraph paragraph3 = new Paragraph() { RsidParagraphAddition = "00DF7DCF", RsidParagraphProperties = "00DF7DCF", RsidRunAdditionDefault = "00DF7DCF", ParagraphId = "7DC6583C", TextId = "756111D6" };

            ParagraphProperties paragraphProperties3 = new ParagraphProperties();
            SpacingBetweenLines spacingBetweenLines2 = new SpacingBetweenLines() { After = "0" };
            Justification justification2 = new Justification() { Val = JustificationValues.Right };

            paragraphProperties3.Append(spacingBetweenLines2);
            paragraphProperties3.Append(justification2);

            Run run3 = new Run();
            Text text2 = new Text();
            text2.Text = $"{GetHeaderDocumentType()} {_ac322DocumentAttachment.Position}";

            run3.Append(text2);

            paragraph3.Append(paragraphProperties3);
            paragraph3.Append(run3);

            textBoxContent2.Append(paragraph3);

            textBox1.Append(textBoxContent2);
            VMLWordProcessing.TextWrap textWrap1 = new VMLWordProcessing.TextWrap() { AnchorX = VMLWordProcessing.HorizontalAnchorValues.Margin };

            shape1.Append(textBox1);
            shape1.Append(textWrap1);

            picture1.Append(shapetype1);
            picture1.Append(shape1);

            alternateContentFallback1.Append(picture1);

            alternateContent1.Append(alternateContentChoice1);
            alternateContent1.Append(alternateContentFallback1);

            run1.Append(runProperties1);
            run1.Append(alternateContent1);

            SdtRun sdtRun1 = new SdtRun();

            SdtProperties sdtProperties1 = new SdtProperties();
            SdtAlias sdtAlias1 = new SdtAlias() { Val = "Document Date" };
            Tag tag1 = new Tag() { Val = "DocumentDate" };
            SdtId sdtId1 = new SdtId() { Val = 873500300 };
            Lock lock1 = new Lock() { Val = LockingValues.SdtLocked };

            SdtPlaceholder sdtPlaceholder1 = new SdtPlaceholder();
            DocPartReference docPartReference1 = new DocPartReference() { Val = "078AEEA586B54232916C9BAA4198A250" };

            sdtPlaceholder1.Append(docPartReference1);
            DataBinding dataBinding1 = new DataBinding() { PrefixMappings = "xmlns:ns0=\'http://schemas.microsoft.com/office/2006/metadata/properties\' xmlns:ns1=\'http://www.w3.org/2001/XMLSchema-instance\' xmlns:ns2=\'http://schemas.microsoft.com/office/infopath/2007/PartnerControls\' xmlns:ns3=\'8c32b968-7bc5-4891-85d2-44af29f14654\' xmlns:ns4=\'http://schemas.microsoft.com/sharepoint/v3\' ", XPath = "/ns0:properties[1]/documentManagement[1]/ns4:DocumentDate[1]", StoreItemId = "{37A86F02-764B-4798-8B51-82D3D75D45C8}" };

            SdtContentDate sdtContentDate1 = new SdtContentDate() { FullDate = System.Xml.XmlConvert.ToDateTime("2019-07-11T11:29:00Z", System.Xml.XmlDateTimeSerializationMode.RoundtripKind) };
            DateFormat dateFormat1 = new DateFormat() { Val = "dd MMMM yyyy" };
            LanguageId languageId1 = new LanguageId() { Val = "en-GB" };
            SdtDateMappingType sdtDateMappingType1 = new SdtDateMappingType() { Val = DateFormatValues.DateTime };
            Calendar calendar1 = new Calendar() { Val = CalendarValues.Gregorian };

            sdtContentDate1.Append(dateFormat1);
            sdtContentDate1.Append(languageId1);
            sdtContentDate1.Append(sdtDateMappingType1);
            sdtContentDate1.Append(calendar1);

            sdtProperties1.Append(sdtAlias1);
            sdtProperties1.Append(tag1);
            sdtProperties1.Append(sdtId1);
            sdtProperties1.Append(lock1);
            sdtProperties1.Append(sdtPlaceholder1);
            sdtProperties1.Append(dataBinding1);
            sdtProperties1.Append(sdtContentDate1);
            SdtEndCharProperties sdtEndCharProperties1 = new SdtEndCharProperties();

            SdtContentRun sdtContentRun1 = new SdtContentRun();

            Run run4 = new Run();
            Text text3 = new Text();
            text3.Text = "11 July 2019";

            run4.Append(text3);

            sdtContentRun1.Append(run4);

            sdtRun1.Append(sdtProperties1);
            sdtRun1.Append(sdtEndCharProperties1);
            sdtRun1.Append(sdtContentRun1);

            paragraph1.Append(paragraphProperties1);
            paragraph1.Append(run1);
            paragraph1.Append(sdtRun1);
            return paragraph1;
        }
    }
}
