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
            const string name = "Monkeys";
            MemoryStream stream = new MemoryStream();
            byte[] array = File.ReadAllBytes("C:/Development/templates/ChangeProposal_template.dotx");
            stream.Write(array,0,array.Length);

            bool result = SharePointFileHandler.CreateNewFile(name, location,stream);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestSharePointFileCheckOut()
        {
            
        }
    }
}
