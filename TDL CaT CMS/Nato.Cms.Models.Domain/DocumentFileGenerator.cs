using System.Collections.Generic;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain
{
    public class DocumentFileGenerator
    {
        private const string TemplatesPath = "{0}/templates/{1}_template.dotx";

        public static bool CreateNewDocument(DocumentFile docFile,Dictionary<string,string> metaTags,DocumentType docType)
        {
            byte[] byteArray = File.ReadAllBytes(string.Format(TemplatesPath, docFile.Location, docType.Name));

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
                File.WriteAllBytes(string.Format("{0}/{1}",docFile.Location,docFile.Name),stream.ToArray());
            }

            return File.Exists(string.Format("{0}/{1}", docFile.Location, docFile.Name));
        }
    }
}
