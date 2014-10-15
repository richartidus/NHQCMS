using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain
{
    public class DocumentFileGenerator
    {
        private const string TemplatesPath = "{0}/templates/{1}_template.dotx";

        public static bool CreateNewDocument(DocumentFile docFile,DocumentType docType,Dictionary<string,string> metaTags)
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
                            var headerText = headerPart.Header.Descendants<Text>();
                            foreach (var t in headerText)
                            {
                                if (t.Text.Contains(tag))
                                {
                                    t.Text = t.Text.Replace(tag, metaTags[tag]);
                                }
                            }
                        }
                        //main document body section
                        var text = doc.MainDocumentPart.Document.Body.Descendants<Text>();
                        foreach (var t in text)
                        {
                            if (t.Text.Contains(tag))
                            {
                               t.Text= t.Text.Replace(tag, metaTags[tag]);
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
