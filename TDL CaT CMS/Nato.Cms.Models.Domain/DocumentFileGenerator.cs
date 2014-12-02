using System.Collections.Generic;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.Text;
using System;
using OpenXmlPowerTools;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain
{
    public class DocumentFileGenerator
    {
        /// <summary>
        /// constant position of the templates for documents
        /// </summary>
        private const string TemplatesPath = "{0}/templates/{1}_template.dotx";

        /// <summary>
        /// create new document
        /// </summary>
        /// <param name="docFile"></param>
        /// <param name="metaTags"></param>
        /// <param name="docType"></param>
        /// <param name="location"></param>
        /// <returns></returns>
        public static bool CreateNewDocument(DocumentFile docFile, Dictionary<string, string> metaTags, DocumentType docType, string location)
        {
            byte[] byteArray = File.ReadAllBytes(string.Format(TemplatesPath, location, docType.Name));

            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(byteArray, 0, byteArray.Length);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(stream, true))
                {
                    string pages = doc.ExtendedFilePropertiesPart.Properties.Pages.InnerText.ToString();
                    metaTags.Add("Pages", pages);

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

                        var footer = doc.MainDocumentPart.FooterParts;
                        foreach (FooterPart footerPart in footer)
                        {
                            var headerText = footerPart.Footer.Descendants<BookmarkStart>();
                            foreach (BookmarkStart bookmark in headerText)
                            {
                                if (bookmark.Name.ToString().Equals(tag))
                                {
                                    bookmark.NextSibling<Run>().GetFirstChild<Text>().Text = metaTags[tag];
                                }
                            }
                        }

                        doc.MainDocumentPart.Document.Save();
                    }
                }
                File.WriteAllBytes(string.Format("{0}/{1}", location, docFile.Name), stream.ToArray());
            }

            return File.Exists(string.Format("{0}/{1}", location, docFile.Name));
        }

        /// <summary>
        /// converts a document to pdf
        /// </summary>
        /// <param name="location"></param>
        /// <param name="docFile"></param>
        /// <returns></returns>
        public static bool ConvertToPdf(string location, DocumentFile docFile)
        {
            string path = string.Format("{0}/{1}", location, docFile.Name);
            string pdfName = string.Format("{0}/{1}", location, docFile.Name.Replace(docFile.DocType.FileType.FileExtension, ".pdf"));
            byte[] byteArray = File.ReadAllBytes(path);
            using (MemoryStream memoryStream = new MemoryStream())
            {
                memoryStream.Write(byteArray, 0, byteArray.Length);
                using (WordprocessingDocument doc = WordprocessingDocument.Open(memoryStream, true))
                {
                    Body body = doc.MainDocumentPart.Document.Body;
                    var first = body.ChildElements.First<Paragraph>();
                    foreach (var part in doc.MainDocumentPart.HeaderParts)
                    {
                        foreach (var innerPart in part.Header)
                        {
                            Paragraph para = body.InsertBefore(new Paragraph(), first);
                            Run run = para.AppendChild(new Run());
                            run.AppendChild(new Text(innerPart.InnerText));
                        }
                    }
                    doc.MainDocumentPart.Document.Save();
                    HtmlConverterSettings settings = new HtmlConverterSettings();
                    XElement html = HtmlConverter.ConvertToHtml(doc, settings);
                    File.WriteAllText(pdfName.Replace("pdf", "html"), html.ToStringNewLineOnAttributes());
                }
            }

            NReco.PdfGenerator.HtmlToPdfConverter converter = new NReco.PdfGenerator.HtmlToPdfConverter();
            byteArray= converter.GeneratePdfFromFile(pdfName.Replace("pdf", "html"), null);
            File.WriteAllBytes(pdfName, byteArray);
            return File.Exists(pdfName);
        }
    }
}
