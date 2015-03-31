using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ionic.Zip;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using Borwell.Library.Xml.OpenXml.Wordprocessing;

namespace BusinessLogicLayer.Reporting.WordDocumentGeneration
{
    public class WordtoDotNetZipPrototypeClass
    {

        public void doDaTest(string wordLocation, string ZipFileLocation)
        {
            using (ZipFile archive = new ZipFile())
            {

                MemoryStream documentMemoryStream = new MemoryStream();
                WordprocessingDocument setUpWordDocument = WordprocessingDocument.Create(documentMemoryStream, WordprocessingDocumentType.Document);
                //Add a main document part to the word document and get reference to the object created 
                MainDocumentPart mainDocumentPart = setUpWordDocument.AddMainDocumentPart();
                mainDocumentPart.Document = new Document();
                mainDocumentPart.Document.Body = new Body();
                mainDocumentPart.Document.Body.AppendChild<Paragraph>(WordprocessingMLHelper.QuickParagraphCreate("Hello World"));
                mainDocumentPart.Document.Save();
                setUpWordDocument.Close();
                documentMemoryStream.Position = 0;
                archive.AddEntry(wordLocation, documentMemoryStream);
                archive.Save(ZipFileLocation);
            }


        }
    }
}
