using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    class OpenXmlContentConverter : IDocumentContentAltChunkConverter
    {
        public Stream ConvertToAltChunkStream(Stream stream)
        {
            var wordProcessingDocument = WordprocessingDocument.Open(stream, true);

            foreach (var sectionProperties in wordProcessingDocument.MainDocumentPart.Document.Descendants<SectionProperties>())
            {
                sectionProperties.Remove();
            }


            foreach(var header in wordProcessingDocument.MainDocumentPart.Document.Descendants<HeaderReference>())
            {
                header.Remove();
            }

            foreach(var footer in wordProcessingDocument.MainDocumentPart.Document.Descendants<FooterReference>())
            {
                footer.Remove();
            }

            wordProcessingDocument.MainDocumentPart.DeleteParts(wordProcessingDocument.MainDocumentPart.HeaderParts);
            wordProcessingDocument.MainDocumentPart.DeleteParts(wordProcessingDocument.MainDocumentPart.FooterParts);

            // Make styles unique
            var allStyles = wordProcessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>();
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
                var elementsUsingStyle = wordProcessingDocument.MainDocumentPart.Document.Descendants<ParagraphStyleId>().ToList();
                elementsUsingStyle = elementsUsingStyle.Where(element => element.Val == style.StyleId.InnerText).ToList();
                foreach (var elementUsingStyle in elementsUsingStyle)
                {
                    elementUsingStyle.Val = styleNewId;
                }

                // Update runs using style to use new ID
                var runElementsUsingStyle = wordProcessingDocument.MainDocumentPart.Document.Elements<RunStyle>().Where(element => element.Val == style.StyleId);
                foreach (var runElementUsingStyle in runElementsUsingStyle)
                {
                    // TODO: Test this
                    runElementUsingStyle.Val = styleNewId;
                }

                if (style.Type.Value == StyleValues.Paragraph && style.Default != null && style.Default == true)
                {
                    var unstyledParagraphs = wordProcessingDocument.MainDocumentPart.Document.Descendants<Paragraph>().Where(p => p.ParagraphProperties == null || p.ParagraphProperties.ParagraphStyleId == null);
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

            wordProcessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Save();

            wordProcessingDocument.MainDocumentPart.Document.Save();
            wordProcessingDocument.Close();

            stream.Position = 0;

            return stream;
        }
    }
}
