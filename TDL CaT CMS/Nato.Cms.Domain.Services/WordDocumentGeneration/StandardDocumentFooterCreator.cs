using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Responsible for producing a standard document footer.
    /// </summary>
    internal class StandardDocumentFooterCreator
    {
        /// <summary>
        /// Creates a footer.
        /// </summary>
        /// <param name="classification">The classification statement to include.</param>
        /// <returns>The footer to add.</returns>
        public Footer CreateFooter(string classification)
        {
            var footer = new Footer();
            footer.AppendChild(CreateFirstLineParagraph(classification));
            footer.AppendChild(CreateSecondLineParagraph());
            return footer;
        }

        /// <summary>
        /// Produces the first line of the footer.
        /// </summary>
        /// <param name="classification">The classification statement to include.</param>
        /// <returns>The first line with correct styling of the footer.</returns>
        private Paragraph CreateFirstLineParagraph(string classification)
        {
            var firstLineParagraph = new Paragraph();
            firstLineParagraph.ParagraphProperties = new ParagraphProperties();
            firstLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };

            var firstLineRun = new Run();
            firstLineRun.RunProperties = new RunProperties();
            firstLineRun.RunProperties.AppendChild(new RunFonts { Ascii = "Arial" });
            firstLineRun.RunProperties.AppendChild(new FontSize { Val = "24" });
            firstLineRun.AppendChild(new Text(classification));
            firstLineParagraph.AppendChild(firstLineRun);

            return firstLineParagraph;
        }

        /// <summary>
        /// Produces the second line of the footer.
        /// </summary>
        /// <returns>The second line with correct styling of the footer.</returns>
        private Paragraph CreateSecondLineParagraph()
        {
            var secondLineParagraph = new Paragraph();
            secondLineParagraph.ParagraphProperties = new ParagraphProperties();
            secondLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };

            // start the field
            Run beginFieldRun = new Run();
            beginFieldRun.AppendChild(new FieldChar { FieldCharType = FieldCharValues.Begin });
            secondLineParagraph.AppendChild(beginFieldRun);

            // add the field
            // PAGE   \* MERGEFORMAT
            var secondLineRun = new Run();
            secondLineRun.RunProperties = new RunProperties();
            secondLineRun.RunProperties.AppendChild(new RunFonts { Ascii = "Arial" });
            secondLineRun.RunProperties.AppendChild(new FontSize { Val = "24" });
            secondLineRun.AppendChild(new FieldCode { Text = @"PAGE \* MERGEFORMAT" });
            secondLineParagraph.AppendChild(secondLineRun);

            // seperate field
            var seperateFieldRun = new Run();
            seperateFieldRun.AppendChild(new FieldChar { FieldCharType = FieldCharValues.Separate });
            secondLineParagraph.AppendChild(seperateFieldRun);

            // end field
            var endFieldRun = new Run();
            endFieldRun.AppendChild(new FieldChar { FieldCharType = FieldCharValues.End });
            secondLineParagraph.AppendChild(endFieldRun);

            return secondLineParagraph;
        }
    }
}
