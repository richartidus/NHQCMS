//using Microsoft.VisualStudio.TestTools.UnitTesting;

//namespace Nato.Cms.SharePoint.Tests
//{
//    [TestClass]
//    public class SharePointfileHandlerTests
//    {
//        /// <summary>
//        /// test that a new document can be created and uploaded to sharepoint successfully
//        /// </summary>
//        [TestMethod]
//        public void TestSharePointFileCreation()
//        {
//            const string groupName = "TDLCaT";
//            const string name = "test.docx";
//            const string localLocation = @"C:\Development\";

//            bool result = SharePointFileHandler.CreateNewFile(name, groupName,localLocation);

//            Assert.IsTrue(result);
//        }

//        [TestMethod]
//        public void TestSharePointFileCheckOut()
//        {
//            const string groupName = "TDLCaT";
//            const string name = "test.docx";
//            const string localPath = @"C:\Development\templates";

//            byte[] arrayBytes = SharePointFileHandler.GetExistingFile(name,groupName,localPath,true);

//            Assert.IsNotNull(arrayBytes);
//            SharePointFileHandler.DiscardCheckout(name, groupName);
//        }

//        [TestMethod]
//        public void DiscardCheckoutTest()
//        {
//            const string groupName = "TDLCaT";
//            const string name = "testDiscardCheckout.docx";
//            const string localPath = @"C:\Development\templates";

//            bool result = SharePointFileHandler.DiscardCheckout(name,groupName);

//            Assert.IsTrue(result);

//            SharePointFileHandler.GetExistingFile(name, groupName, localPath,true);
//        }

//        [TestMethod]
//        public void CheckInWithDescription_Test()
//        {
//            const string fileName = "testCheckInWithDescription.dotx";
//            const string groupName = "TDLCaT";
//            const string localPath = @"C:\Development\templates";
//            const string description = "Checkin Test";
//            const string email = "cms-support@borwell.com";

//            bool result = SharePointFileHandler.CheckInWithChangeDescription(fileName, groupName, description, localPath, email);

//            Assert.IsTrue(result);

//            SharePointFileHandler.GetExistingFile(fileName, groupName, localPath,true);
//        }

//        [TestMethod]
//        public void CheckAvailability_Test()
//        {
//            const string groupName = "TDLCaT";
//            const string email = "jack.madderson@borwell.com";
//            const string fileName = "testCheckInWithDescription.dotx";
//            const string name = "test.docx";

//            Assert.IsTrue(SharePointFileHandler.CheckDocumentAvailability(name,groupName,email));
//            Assert.IsFalse(SharePointFileHandler.CheckDocumentAvailability(fileName,groupName,email));
//        }
//    }
//}
