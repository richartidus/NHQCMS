using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Borwell.Library.Xml.OpenXml.Wordprocessing
{
    /// <summary>
    /// Static class contiaining static helper functions that make writing word documents easier
    /// </summary>
    public static class WordprocessingMLHelper
    {




        /// <summary>
        /// A helper method to the OpenXml Wordprocessing paragraph object that allows for a quick paragraph to be created with the appropriate run and text object
        /// </summary>
        /// <param name="paragraphText">Text to add to the paragraph</param>
        /// <returns></returns>
        public static Paragraph QuickParagraphCreate(string paragraphText)
        {
            Paragraph paragraph = new Paragraph();
            Run paragraphRun = new Run();
            Text runText = new Text(paragraphText);
            paragraphRun.AppendChild<Text>(runText);
            paragraph.AppendChild<Run>(paragraphRun);
            return paragraph;
        }

        /// <summary>
        /// Creates a parahraph and sets its style to be that of the style id supplied
        /// </summary>
        /// <param name="paragraphText">Text to add to the paragraph</param>
        /// <param name="styleID">Style Id that this paragrahp will be associated with</param>
        /// <returns>New paragraph with style id information</returns>
        public static Paragraph QuickParagraphCreateWithStyle(string paragraphText, string styleID)
        {
            //call the standard quick create and append styleid information
            Paragraph newParagraph = QuickParagraphCreate(paragraphText);
            newParagraph.ParagraphProperties = new ParagraphProperties { ParagraphStyleId = new ParagraphStyleId { Val = styleID } };
            return newParagraph;
        }

        /// <summary>
        /// Very quick conversion helper method. Number of measurment values in word ML expect to use TWIPs(Twentith of a point) as a string for placement
        /// </summary>
        /// <param name="centimetre"></param>
        /// <returns>TWIP value as as string</returns>
        public static string CentimetreToTwipAsString(double centimetre)
        {
            //There are 567 TWIPs to a centimetre     
            return CentimetreToTwip(centimetre).ToString();
        }

        public static double CentimetreToTwip(double centimetre)
        {
            //There are 567 TWIPs to a centimetre
            const int numberOfTwipsToCentimetre = 567;
            return (numberOfTwipsToCentimetre * centimetre);
        }
    }
}
