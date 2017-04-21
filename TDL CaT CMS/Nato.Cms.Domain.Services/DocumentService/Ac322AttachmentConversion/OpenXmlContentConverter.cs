using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    /// <summary>
    /// Prepares a <see cref="WordprocessingDocument"/> to be used in an <see cref="AltChunk"/> within another
    /// document.
    /// </summary>
    internal class OpenXmlContentConverter : IDocumentContentAltChunkConverter
    {
        private WordprocessingDocument _wordprocessingDocument;

        /// <summary>
        /// Prepare a <see cref="WordprocessingDocument"/> to be used in an <see cref="AltChunk"/> within another
        /// document.
        /// </summary>
        /// <param name="stream"><see cref="Stream"/> containing <see cref="WordprocessingDocument"/>.</param>
        /// <returns><see cref="Stream"/> to be used in another documents as a <see cref="AltChunk"/>.</returns>
        public Stream ConvertToAltChunkStream(Stream stream)
        {
            _wordprocessingDocument = WordprocessingDocument.Open(stream, true);

            foreach (var sectionProperties in _wordprocessingDocument.MainDocumentPart.Document.Descendants<SectionProperties>())
            {
                sectionProperties.Remove();
            }

            foreach(var header in _wordprocessingDocument.MainDocumentPart.Document.Descendants<HeaderReference>())
            {
                header.Remove();
            }

            foreach(var footer in _wordprocessingDocument.MainDocumentPart.Document.Descendants<FooterReference>())
            {
                footer.Remove();
            }

            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.HeaderParts);
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.FooterParts);

            // Make styles unique
            var allStyles = _wordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>();
            foreach (var style in allStyles)
            {
                var styleNewId = $"style-{Guid.NewGuid()}-{style.StyleId}";

                // Update inheriting styles to use new ID
                var inheritingStyles = allStyles.Where(a => a.BasedOn != null && a.BasedOn.Val == style.StyleId.InnerText);
                foreach (var inheritingStyle in inheritingStyles)
                {
                    inheritingStyle.BasedOn.Val = styleNewId;
                }

                // Update paragraphs using style to use new ID
                var elementsUsingStyle = _wordprocessingDocument.MainDocumentPart.Document.Descendants<ParagraphStyleId>().ToList();
                elementsUsingStyle = elementsUsingStyle.Where(element => element.Val == style.StyleId.InnerText).ToList();
                foreach (var elementUsingStyle in elementsUsingStyle)
                {
                    elementUsingStyle.Val = styleNewId;
                }

                // Update runs using style to use new ID
                var runElementsUsingStyle = _wordprocessingDocument.MainDocumentPart.Document.Elements<RunStyle>().Where(element => element.Val == style.StyleId);
                foreach (var runElementUsingStyle in runElementsUsingStyle)
                {
                    // TODO: Test this
                    runElementUsingStyle.Val = styleNewId;
                }

                if (style.Type.Value == StyleValues.Paragraph && style.Default != null && style.Default == true)
                {
                    var unstyledParagraphs = _wordprocessingDocument.MainDocumentPart.Document.Descendants<Paragraph>().Where(p => p.ParagraphProperties == null || p.ParagraphProperties.ParagraphStyleId == null);
                    foreach (var unstyleParagraph in unstyledParagraphs)
                    {
                        if (unstyleParagraph.ParagraphProperties == null)
                        {
                            unstyleParagraph.ParagraphProperties = new ParagraphProperties();
                        }

                        unstyleParagraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = styleNewId };
                    }

                    style.Default = false;
                }

                // Update style itself.
                style.StyleId = styleNewId;

                if (style.StyleName != null)
                {
                    style.StyleName = new StyleName { Val = $"Attachment Style {Guid.NewGuid()}" };
                }
            }

            _wordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Save();

            _wordprocessingDocument.MainDocumentPart.Document.Save();
            _wordprocessingDocument.Close();

            stream.Position = 0;

            return stream;
        }
    }
}
