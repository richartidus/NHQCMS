using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class DocumentFileGenerator_Tests
    {
        [TestMethod]
        [DeploymentItem(@"ProjectAssets\ChangeProposal_template.dotx", @"templates\")]
        public void NewDocumentGenerated_Test()
        {

            var location = GetTestAssetLocation();
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId","MlDocs","Pages" };
            FileType type = new FileType("doc", ".docx", "");
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP", 1,1){FileType = type};
            Document file = new Document(1,1,1){DocType = docType};
            
            FileRevision fileRevision = new FileRevision(1,1,1,0,"test",1,"test",1,1){Document = file,FileType = type};
            
                  
            Dictionary<string, string> metaTags = tagList.Where(t=>!t.Equals("Pages")).ToDictionary(tag => tag, tag => "test");

            Assert.IsTrue(DocumentFileGenerator.CreateNewDocument(fileRevision,metaTags,docType,location),"File was not created");
        }

        /// <summary>
        /// Determines where on the machine exectuing the test the test asses are located
        /// </summary>
        /// <returns></returns>
        private string GetTestAssetLocation()
        {
            var assemblyLocation = Assembly.GetExecutingAssembly().GetName().CodeBase;
            var assemblyExecutingDirectoryAsUri = Path.GetDirectoryName(assemblyLocation);
            var assemblyExecutingDirectoryAsFilePath = new Uri(assemblyExecutingDirectoryAsUri).LocalPath;
            string location = assemblyExecutingDirectoryAsFilePath + @"";
            return location;
        }

        [TestMethod]
        [DeploymentItem(@"ProjectAssets\MockCPDocument.docx")]
        public void ConvertToPdf_Test()
        {
            string location = GetTestAssetLocation();
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId" };
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP", 1,1) { FileType = new FileType("WordDoc", ".docx", ".dotx") };
            Document file = new Document(1, 1, 1) { DocType = docType };
            FileType type = new FileType("doc",".docx","");
            FileRevision fileRevision = new FileRevision(1, 1, 1, 0, "test", 1, "MockCPDocument", 1, 1) { Document = file, FileType = type };

            Assert.IsTrue(DocumentFileGenerator.ConvertToPdf(location, fileRevision));
        }
    }
}
