using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Responsible for creating a footer to append against the document
    /// </summary>
    /// <remarks>
    /// Footer format is as follows:
    /// NATO UNCLASSIFIED
    ///      1
    /// </remarks>
    internal class StandardNatoDocumentFooterCreator
    {
        public Footer CreateFooter()
        {
            // Create the footer part that footer will be contained and then creater footer and attach            
            var footer = CreateDocumentFooter();
            return footer;
        }

        public Footer CreateFooter(Paragraph paragraph)
        {
            // Create the footer part that footer will be contained and then creater footer and attach            
            var footer = CreateDocumentFooter();
            footer.InsertAt(paragraph, 0);
            return footer;
        }

        /// <summary>
        /// Builds the standard NATO document footer object
        /// </summary>
        /// <returns>Created document footer</returns>
        private Footer CreateDocumentFooter()
        {
            var footer = new Footer();

            // Produce the paragraph containing the first and second lines of the footer
            Paragraph firstLineParagraph = CreateFirstLineParagraph();
            Paragraph secondLineParagraph = CreateSecondLineParagraph();

            // append the lines to the footer
            footer.AppendChild<Paragraph>(secondLineParagraph);
            footer.AppendChild<Paragraph>(firstLineParagraph);
            return footer;
        }

        /// <summary>
        /// Produces the first line of the footer
        /// </summary>
        /// <returns>The first line with correct styling of the footer</returns>
        private Paragraph CreateFirstLineParagraph()
        {
            Paragraph firstLineParagraph = new Paragraph();
            firstLineParagraph.ParagraphProperties = new ParagraphProperties();
            firstLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };
            Run firstLineRun = new Run();
            firstLineRun.RunProperties = new RunProperties();
            firstLineRun.RunProperties.AppendChild<Bold>(new Bold());
            firstLineRun.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            firstLineRun.RunProperties.AppendChild<FontSize>(new FontSize { Val = "24" });
            firstLineRun.AppendChild<Text>(new Text("NATO UNCLASSIFIED"));
            firstLineParagraph.AppendChild<Run>(firstLineRun);
            return firstLineParagraph;
        }

        /// <summary>
        /// Creates the second line of the footer
        /// </summary>
        /// <returns>The second line with correct styling </returns>
        private Paragraph CreateSecondLineParagraph()
        {
            Paragraph secondLineParagraph = new Paragraph();
            secondLineParagraph.ParagraphProperties = new ParagraphProperties();
            secondLineParagraph.ParagraphProperties.Justification = new Justification
            {
                Val = JustificationValues.Center
            };

            // start the field
            Run beginFieldRun = new Run();
            beginFieldRun.AppendChild<FieldChar>(new FieldChar { FieldCharType = FieldCharValues.Begin });
            secondLineParagraph.AppendChild<Run>(beginFieldRun);

            // add the field
            // PAGE   \* MERGEFORMAT
            Run secondLineRun = new Run();
            secondLineRun.RunProperties = new RunProperties();
            secondLineRun.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            secondLineRun.RunProperties.AppendChild<FontSize>(new FontSize { Val = "24" });
            secondLineRun.AppendChild<FieldCode>(new FieldCode { Text = @"PAGE \* MERGEFORMAT" });
            secondLineParagraph.AppendChild<Run>(secondLineRun);

            // seperate field
            Run seperateFieldRun = new Run();
            seperateFieldRun.AppendChild<FieldChar>(new FieldChar { FieldCharType = FieldCharValues.Separate });
            secondLineParagraph.AppendChild<Run>(seperateFieldRun);

            // end field
            Run endFieldRun = new Run();
            endFieldRun.AppendChild<FieldChar>(new FieldChar { FieldCharType = FieldCharValues.End });
            secondLineParagraph.AppendChild<Run>(endFieldRun);
            return secondLineParagraph;
        }
    }
}
