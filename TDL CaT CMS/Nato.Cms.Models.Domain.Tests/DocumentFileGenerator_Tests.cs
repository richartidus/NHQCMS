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
        [DeploymentItem(@"ProjectAssets\ChangeProposal_template.dotx")]
        public void NewDocumentGenerated_Test()
        {

            var location = GetTestAssetLocation();
            List<string> tagList = new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId","MlDocs","Pages" };
            FileType type = new FileType("doc", ".docx", "");
            DocumentType docType = new DocumentType(tagList, "ChangeProposal", "Change Proposal", "CP", 1,1){FileType = type};
            Document document = new Document(1,1,1){DocumentType = docType};

            var file = new File("test", type, new User());
            var releasability = new Releasability("");
            var classification = new Classification("Unclassified", true);

            var meeting = new Meeting(1, DateTime.Now.Date, DateTime.Now.AddDays(5).Date, new Group("TDL CaT"));



            Revision fileRevision = new Revision("test",0,meeting,classification,releasability,file){Document = document};
            
                  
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
            var user = new User();
            Document document = new Document(1, 1, 1) { DocumentType = docType };
            FileType type = new FileType("doc",".docx","");
            
             var file = new File("test", type, new User());
            var releasability = new Releasability("");
            var classification = new Classification("Unclassified", true);

            var meeting = new Meeting(1, DateTime.Now.Date, DateTime.Now.AddDays(5).Date, new Group("TDL CaT"));


            Revision fileRevision = new Revision("test",0,meeting,classification,releasability,file){Document = document};
            

            Assert.IsTrue(DocumentFileGenerator.ConvertToPdf(location, fileRevision));
        }
    }
}
