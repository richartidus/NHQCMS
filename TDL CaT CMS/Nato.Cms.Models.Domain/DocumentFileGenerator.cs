using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;

namespace Nato.Cms.Models.Domain
{
    public class DocumentFileGenerator
    {
        private const string TemplatesPath = "{0}/templates/{1}.dotx";

        public static bool CreateNewDocument(string fileName, string templateName,string folderName)
        {
            byte[] byteArray = System.IO.File.ReadAllBytes(string.Format(TemplatesPath, folderName, templateName));
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(byteArray,0,byteArray.Length);
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(stream, true))
                {
                    //TODO - put file manipulation HERE//
                    var meta = wordDoc.MainDocumentPart.CustomXmlParts.ToList();
                    
                }

                System.IO.File.WriteAllBytes(string.Format("{0}/{1}",folderName,fileName),stream.ToArray());
            }
            return true;
        }
    }
}
