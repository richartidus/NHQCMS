using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class DocumentFileGenerator_Tests
    {
        [TestMethod]
        public void NewDocumentGenerated_Test()
        {
            const string location = @"C:\Development";
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId","MlDocs","Pages" };
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP", 1);
            DocumentFile file = new DocumentFile(1,1,1,1,1,1,1,1,1){RevisionNumber = 1,Name="testDoc.docx",DocType = docType};
            

            
            Dictionary<string, string> metaTags = tagList.Where(t=>!t.Equals("Pages")).ToDictionary(tag => tag, tag => "test");

            Assert.IsTrue(DocumentFileGenerator.CreateNewDocument(file,metaTags,docType,location),"File was not created");
        }

        [TestMethod]
        public void ConvertToPdf_Test()
        {
            const string location = @"C:\Development";
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId" };
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP", 1) { FileType = new FileType("WordDoc", ".docx", ".dotx") };
            DocumentFile file = new DocumentFile(1, 1, 1, 1, 1, 1, 1, 1, 1) { RevisionNumber = 1, Name = "testDoc.docx", DocType = docType };

            Assert.IsTrue(DocumentFileGenerator.ConvertToPdf(location, file));
        }
    }
}
