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
            const string location = "TDLCaT";
            const string name = "test.docx";
            const string localLocation = @"C:\Development\";

            bool result = SharePointFileHandler.CreateNewFile(name, location,localLocation);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestSharePointFileCheckOut()
        {
            const string location = "TDLCaT";
            const string name = "test.docx";
            const string localPath = @"C:\Development\templates";

            byte[] arrayBytes = SharePointFileHandler.GetExistingFile(name,location,localPath);

            Assert.IsNotNull(arrayBytes);
        }
    }
}
