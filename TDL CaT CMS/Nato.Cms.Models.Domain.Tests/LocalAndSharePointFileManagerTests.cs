//using System.Collections.Generic;
//using System.Linq;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Nato.Cms.SharePoint;

//namespace Nato.Cms.Models.Domain.Tests
//{
//    [TestClass]
//    public class LocalAndSharePointFileManagerTests
//    {
//        private static readonly Group TestGroup = new Group(1, "TDLCaT") {DocumentPrefix = "TDL"};

//        private static readonly List<string> TagList = new List<string>
//        {
//            "Title",
//            "DocNumber",
//            "ConfigItem",
//            "Revisions",
//            "Group",
//            "Classification",
//            "Releasability",
//            "GroupId"
//        };

//        private static readonly DocumentType TestDocType = new DocumentType(TagList, "ChangeProposal", "Change Proposal",
//            "CP");

//        private static readonly DocumentFile TestFile = new DocumentFile(1, 1, 1, 1, 1)
//        {
//            RevisionNumber = 1,
//            Name = "testDoc.docx",
//            DocType = TestDocType
//        };

//        private static readonly Dictionary<string, string> MetaTags = TagList.ToDictionary(tag => tag, tag => "test");

//        [TestMethod]
//        public void A_DocumentCreationAndUpload_Test()
//        {
//            string result = LocalAndSharePointFileManager.NewDocument(TestFile, MetaTags, TestGroup.Name,TestDocType);

//            Assert.IsTrue(result.Equals(LocalAndSharePointFileManager.Success), result);
//        }

//        /// <summary>
//        /// this test will open the document locally, close document once test is completed.
//        /// </summary>
//        [TestMethod]
//        public void B_DocumentCheckoutAndOpen_Test()
//        {
//            string file;
//            string result = LocalAndSharePointFileManager.CheckoutDocument(TestGroup.Name, TestFile.Name,true,out file);

//            Assert.IsTrue(result.Equals(LocalAndSharePointFileManager.Success), result);
//            Assert.IsNotNull(file);
//        }


//        /// <summary>
//        /// this test will fail initially due to previous test opening the file, close document and rerun test.
//        /// </summary>
//        [TestMethod]
//        public void C_DiscardCheckoutAndRemoveLocalFile_Test()
//        {
//            string result = LocalAndSharePointFileManager.DiscardCheckoutAndDeleteLocalFile(TestGroup.Name, TestFile.Name);
//            Assert.IsTrue(result.Equals(LocalAndSharePointFileManager.Success), result);
//        }

//        [TestMethod]
//        public void CheckInWithDescriptionAndRemoveLocalFile_Test()
//        {
//            const string localPath = @"C:\Development\templates";
//            string result = LocalAndSharePointFileManager.CheckInDocumentChangesWithDescription(TestGroup.Name,
//                "testCheckInWithDescription.dotx", "Test Checkin", "cms-support@borwell.com");

//            Assert.IsTrue(result.Equals(LocalAndSharePointFileManager.Success), result);

//            SharePointFileHandler.GetExistingFile("testCheckInWithDescription.dotx", TestGroup.Name, localPath,true);
//        }
//    }
//}
