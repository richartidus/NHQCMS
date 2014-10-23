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
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId" };
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP");
            DocumentFile file = new DocumentFile(1,1,1,1,1){RevisionNumber = 1,Location = location,Name="testDoc.docx",DocType = docType};
            

            
            Dictionary<string, string> metaTags = tagList.ToDictionary(tag => tag, tag => "test");

            Assert.IsTrue(DocumentFileGenerator.CreateNewDocument(file,metaTags,docType),"File was not created");
        }
    }
}
