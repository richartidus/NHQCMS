using System;
using System.Collections.Generic;
using System.IO;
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
            Uri location = new Uri(@"C:\Development");
            DocumentFile file = new DocumentFile(1){RevisionNumber = 1,Location = location,Name="testDoc.docx"};
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]","[GroupId]" };

            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP");
            Dictionary<string, string> metaTags = tagList.ToDictionary(tag => tag, tag => "test");

            DocumentFileGenerator.CreateNewDocument(file,docType,metaTags);

            Assert.IsTrue(File.Exists(@"C:\Development\testDoc.docx"));
        }
    }
}
