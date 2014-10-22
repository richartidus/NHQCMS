using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.SharePoint.Tests
{
    [TestClass]
    public class SharePointfileHandlerTests
    {
        /// <summary>
        /// test that a new document can be created and uploaded to sharepoint successfully
        /// </summary>
        [TestMethod]
        public void TestSharePointFileCreation()
        {
            const string groupName = "TDLCaT";
            const string name = "test.docx";
            const string localLocation = @"C:\Development\";

            bool result = SharePointFileHandler.CreateNewFile(name, groupName,localLocation);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestSharePointFileCheckOut()
        {
            const string groupName = "TDLCaT";
            const string name = "test.docx";
            const string localPath = @"C:\Development\templates";

            byte[] arrayBytes = SharePointFileHandler.GetExistingFile(name,groupName,localPath);

            Assert.IsNotNull(arrayBytes);
            SharePointFileHandler.DiscardCheckout(name, groupName);
        }

        [TestMethod]
        public void DiscardCheckoutTest()
        {
            const string groupName = "TDLCaT";
            const string name = "testDiscardCheckout.docx";
            const string localPath = @"C:\Development\templates";

            bool result = SharePointFileHandler.DiscardCheckout(name,groupName);

            Assert.IsTrue(result);

            SharePointFileHandler.GetExistingFile(name, groupName, localPath);
        }
    }
}
