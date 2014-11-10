using System.Collections.Generic;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.Text;
using System;

namespace Nato.Cms.Models.Domain
{
    public class DocumentFileGenerator
    {
        private const string TemplatesPath = "{0}/templates/{1}_template.dotx";

        public static bool CreateNewDocument(DocumentFile docFile,Dictionary<string,string> metaTags,DocumentType docType,string location)
        {
            byte[] byteArray = File.ReadAllBytes(string.Format(TemplatesPath, location, docType.Name));

            using (MemoryStream stream=new MemoryStream())
            {
                stream.Write(byteArray,0,byteArray.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(stream,true))
                {
                    doc.ChangeDocumentType(WordprocessingDocumentType.Document);
                    foreach (string tag in docType.ParagraphTags)
                    {
                        //document header section
                        var header = doc.MainDocumentPart.HeaderParts;

                        foreach (HeaderPart headerPart in header)
                        {
                            var headerText = headerPart.Header.Descendants<BookmarkStart>();
                            foreach (BookmarkStart bookmark in headerText)
                            {
                                if (bookmark.Name.ToString().Equals(tag))
                                {
                                    bookmark.NextSibling<Run>().GetFirstChild<Text>().Text = metaTags[tag];
                                }
                            }
                        }
                        //main document body section
                        IEnumerable<BookmarkStart> bookmarks = doc.MainDocumentPart.Document.Body.Descendants<BookmarkStart>();
                        foreach (BookmarkStart bookmark in bookmarks)
                        {
                            if (bookmark.Name.ToString().Equals(tag))
                            {
                                bookmark.NextSibling<Run>().GetFirstChild<Text>().Text = metaTags[tag];
                            }
                        }
                        doc.MainDocumentPart.Document.Save();
                    }
                }
                File.WriteAllBytes(string.Format("{0}/{1}",location,docFile.Name),stream.ToArray());
            }

            return File.Exists(string.Format("{0}/{1}", location, docFile.Name));
        }

        public static bool ConvertToPdf(string location, DocumentFile docFile)
        {
            string path=string.Format("{0}/{1}", location, docFile.Name);
            string pdfName = docFile.Name.Replace(docFile.DocType.FileType.FileExtension, ".pdf");
            using (WordprocessingDocument doc = WordprocessingDocument.Open(path,true))
            {
                using (PdfDocument pdf = new PdfDocument())
                {
                    PdfPage page = pdf.AddPage();
                    XGraphics graph = XGraphics.FromPdfPage(page);
                    OpenXmlElement element = doc.MainDocumentPart.Document.Body;
                    
                    int yPoint = 40;
                    foreach (OpenXmlElement piece in element.Elements())
                    {
                        graph.DrawString(GetPlainText(piece), new XFont("Verdana", 14), XBrushes.Black, new XRect(20,yPoint,page.Width.Point, 40), XStringFormats.TopLeft);
                        yPoint += 40;
                    }

                    pdf.Save(string.Format("{0}/{1}", location, pdfName));
                }
            }
            return File.Exists(string.Format("{0}/{1}", location, pdfName));
        }

        /// <summary>
        ///  Read Plain Text in all XmlElements of word document
        ///  code obtained from https://code.msdn.microsoft.com/office/CSOpenXmlGetPlainText-554918c3
        /// </summary>
        /// <param name="element">XmlElement in document</param>
        /// <returns>Plain Text in XmlElement</returns>
        private static string GetPlainText(OpenXmlElement element)
        {
            StringBuilder PlainTextInWord = new StringBuilder();
            foreach (OpenXmlElement section in element.Elements())
            {
                switch (section.LocalName)
                {
                    // Text
                    case "t":
                        PlainTextInWord.Append(section.InnerText);
                        break;

                    case "cr":                          // Carriage return
                    case "br":                          // Page break
                        PlainTextInWord.Append(Environment.NewLine);
                        break;

                    // Tab
                    case "tab":
                        PlainTextInWord.Append("\t");
                        break;

                    // Paragraph
                    case "p":
                        PlainTextInWord.Append(GetPlainText(section));
                        PlainTextInWord.AppendLine(Environment.NewLine);
                        break;

                    default:
                        PlainTextInWord.Append(GetPlainText(section));
                        break;
                }
            }

            return PlainTextInWord.ToString();
        }
    }
}
