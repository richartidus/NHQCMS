using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration
{
    /// <summary>
    /// Responsible for producing a standard Nato Document header and appending to a word document
    /// </summary>
    /// <remarks>
    /// Currently removes existing header parts and replace with standard
    /// Format of the standard NATO header is as follows:
    ///       NATO UNCLASSIFIED
    /// Releasable to EAPC and Australia
    /// </remarks>
    internal class StandardNatoDocumentHeaderCreator
    {
        /// <summary>
        /// Appends a header to the supplied document document
        /// </summary>
        /// <param name="document">The document header to append to</param>
        /// <returns>Header part that was appended.</returns>
        public Header CreateHeader(string releasability)
        {
            //create a new header for the document,create header and then return      
            var header = CreateDocumentHeader(releasability);
            return header;
        }

        /// <summary>
        /// Creates the header document 
        /// </summary>
        /// <returns></returns>
        private Header CreateDocumentHeader(string releasability)
        {
            var header = new Header();
            //firstline run
            Paragraph firstLineParagraph = CreateHeaderFirstLine();
            //secondline run
            Paragraph secondLineParagraph = CreateHeaderSecondLine(releasability);
            header.AppendChild<Paragraph>(firstLineParagraph);
            header.AppendChild<Paragraph>(secondLineParagraph);
            return header;
        }

        /// <summary>
        /// Creates document headers second line with correct formatting in a paragraph
        /// </summary>
        /// <returns>The second line as a header</returns>
        private Paragraph CreateHeaderSecondLine(string releasability)
        {
            Paragraph secondLineParagraph = new Paragraph();
            secondLineParagraph.ParagraphProperties = new ParagraphProperties();
            secondLineParagraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };
            Run secondLineRun = new Run();
            secondLineRun.RunProperties = new RunProperties();
            secondLineRun.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            secondLineRun.RunProperties.AppendChild<FontSize>(new FontSize { Val = "22" });
            secondLineRun.AppendChild<Text>(new Text("Releasable to " + releasability));
            secondLineParagraph.AppendChild<Run>(secondLineRun);
            return secondLineParagraph;
        }

        /// <summary>
        /// Creates the first line of the header with correct formatting as a paragraph
        /// </summary>
        /// <returns></returns>
        private Paragraph CreateHeaderFirstLine()
        {
            Paragraph firstLineParagraph = new Paragraph();
            firstLineParagraph.ParagraphProperties = new ParagraphProperties();
            firstLineParagraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };
            Run firstLineRun = new Run();
            firstLineRun.RunProperties = new RunProperties();
            firstLineRun.RunProperties.AppendChild<Bold>(new Bold());
            firstLineRun.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            firstLineRun.RunProperties.AppendChild<FontSize>(new FontSize { Val = "28" });
            firstLineRun.AppendChild<Text>(new Text("NATO UNCLASSIFIED"));
            firstLineParagraph.AppendChild<Run>(firstLineRun);
            return firstLineParagraph;
        }

    }
}
