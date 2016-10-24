using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Responsible for producing a standard document header.
    /// </summary>
    internal class StandardDocumentHeaderCreator
    {
        /// <summary>
        /// Creates a header.
        /// </summary>
        /// <param name="classification">The classification statement to include.</param>
        /// <param name="releasability">The releasability statement to include.</param>
        /// <returns>The header to add.</returns>
        public Header CreateHeader(string classification, string releasability)
        {
            var header = new Header();
            header.AppendChild(CreateHeaderFirstLine(classification));
            header.AppendChild(CreateHeaderSecondLine(releasability));
            return header;
        }

        /// <summary>
        /// Produces the first line of the header.
        /// </summary>
        /// <param name="classification">The classification statement to include.</param>
        /// <returns>The first line with correct styling of the header.</returns>
        private Paragraph CreateHeaderFirstLine(string classification)
        {
            var firstLineParagraph = new Paragraph();
            firstLineParagraph.ParagraphProperties = new ParagraphProperties();
            firstLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };

            var firstLineRun = new Run();
            firstLineRun.RunProperties = new RunProperties();
            firstLineRun.RunProperties.AppendChild(new Bold());
            firstLineRun.RunProperties.AppendChild(new RunFonts { Ascii = "Arial" });
            firstLineRun.RunProperties.AppendChild(new FontSize { Val = "28" });
            firstLineRun.AppendChild(new Text(classification));
            firstLineParagraph.AppendChild(firstLineRun);

            return firstLineParagraph;
        }

        /// <summary>
        /// Produces the second line of the header.
        /// </summary>
        /// <param name="releasability">The releasability statement to include.</param>
        /// <returns>The second line with correct styling of the header.</returns>
        private Paragraph CreateHeaderSecondLine(string releasability)
        {
            var secondLineParagraph = new Paragraph();
            secondLineParagraph.ParagraphProperties = new ParagraphProperties();
            secondLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };

            var secondLineRun = new Run();
            secondLineRun.RunProperties = new RunProperties();
            secondLineRun.RunProperties.AppendChild(new RunFonts { Ascii = "Arial" });
            secondLineRun.RunProperties.AppendChild(new FontSize { Val = "24" });
            secondLineRun.AppendChild(new Text($"Releasable to {releasability}"));
            secondLineParagraph.AppendChild(secondLineRun);

            return secondLineParagraph;
        }
    }
}
