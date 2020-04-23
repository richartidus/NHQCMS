using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Linq;

namespace Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing
{
    /// <summary>
    /// Static class containing static helper functions that make writing word documents easier.
    /// </summary>
    public static class WordprocessingMLHelper
    {
        /// <summary>
        /// Creates a bookmark for hyperlinks at begining of paragraph.
        /// </summary>
        /// <param name="paragraph">The paragraph to insert the bookmark for.</param>
        /// <param name="bookmarkName">The bookmark name to use.</param>
        public static void AddBookmark(Paragraph paragraph, string bookmarkName)
        {
            var bookmarkStart = new BookmarkStart() { Id = bookmarkName, Name = bookmarkName };
            var bookmarkEnd = new BookmarkEnd() { Id = bookmarkName };

            paragraph.InsertAt(bookmarkStart, 0);
            paragraph.InsertAfter(bookmarkEnd, bookmarkStart);
        }

        /// <summary>
        /// Generates an OpenXml Wordprocessing <see cref="Paragraph"/> with the provided text.
        /// </summary>
        /// <param name="paragraphText">The text to add to the <see cref="Paragraph"/>.</param>
        /// <returns>The generated <see cref="Paragraph"/>.</returns>
        public static Paragraph QuickParagraphCreate(string paragraphText)
        {
            var paragraph = new Paragraph();

            var paragraphRun = new Run();

            var lines = paragraphText.Split(new string[] { "\n" }, StringSplitOptions.None);

            foreach (var line in lines)
            {
                paragraphRun.AppendChild(new Text(line));
                paragraphRun.AppendChild(new Break());
            }

            paragraphRun.Elements<Break>().Last().Remove();
            paragraph.AppendChild(paragraphRun);

            return paragraph;
        }

        /// <summary>
        /// Generates an OpenXml Wordprocessing <see cref="Paragraph"/> with the provided text and style.
        /// </summary>
        /// <param name="paragraphText">The text to add to the <see cref="Paragraph"/>.</param>
        /// <param name="styleID">The style to associate with the <see cref="Paragraph"/>.</param>
        /// <returns>The generated <see cref="Paragraph"/> with style.</returns>
        public static Paragraph QuickParagraphCreateWithStyle(string paragraphText, string styleID)
        {
            // Call the standard quick create and append styleid information.
            var newParagraph = QuickParagraphCreate(paragraphText);
            newParagraph.ParagraphProperties = new ParagraphProperties
            {
                ParagraphStyleId = new ParagraphStyleId { Val = styleID }
            };
            return newParagraph;
        }

        /// <summary>
        /// Convert from Centimetres to TWIPs, as a string.
        /// </summary>
        /// <remarks>See https://support.microsoft.com/en-gb/kb/76388</remarks>
        /// <param name="centimetre">The centimetre value to convert.</param>
        /// <returns>The TWIPs value, as as string.</returns>
        public static string CentimetreToTwipAsString(double centimetre)
        {
            // There are 567 TWIPs to a centimetre
            return CentimetreToTwip(centimetre).ToString();
        }

        /// <summary>
        /// Convert from Centimetres to TWIPs.
        /// </summary>
        /// <remarks>See https://support.microsoft.com/en-gb/kb/76388</remarks>
        /// <param name="centimetre">The centimetre value to convert.</param>
        /// <returns>The TWIPs value.</returns>
        public static double CentimetreToTwip(double centimetre)
        {
            // There are 567 TWIPs to a centimetre
            const int numberOfTwipsToCentimetre = 567;
            return numberOfTwipsToCentimetre * centimetre;
        }

        /// <summary>
        /// Convert from Points to Centimetres.
        /// </summary>
        /// <remarks>See https://support.microsoft.com/en-gb/kb/76388</remarks>
        /// <param name="point">The point value to convert.</param>
        /// <returns>The Centimetres value.</returns>
        public static double PointToCentimetre(double point)
        {
            // There are 20 TWIPs to a point.
            const int numberOfTwipsToPoint = 20;

            // There are 567 TWIPs to a centimetre.
            const int numberOfTwipsToCentimetre = 567;

            // Convert a point into TWIPs, then convert into centimetres.
            return (point * numberOfTwipsToPoint) / numberOfTwipsToCentimetre;
        }
    }
}
