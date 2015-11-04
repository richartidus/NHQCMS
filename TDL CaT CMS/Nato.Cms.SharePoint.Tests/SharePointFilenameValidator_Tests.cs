using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.SharePoint.Tests
{
    /// <summary>
    /// Tests for the SharePointFilenameValidator class.
    /// </summary>
    [TestClass]
    public class SharePointFilenameValidator_Tests
    {
        /// <summary>
        /// Ensures that ~ are replaced in a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_EscapesTilde_Test()
        {
            const string INVALID_FILENAME = "Invalid~Filename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual("Invalid_Filename.doc", escapedFilename);
        }

        /// <summary>
        /// Ensures that # are replaced in a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_EscapesNumberSign_Test()
        {
            const string INVALID_FILENAME = "Invalid#Filename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual("Invalid_Filename.doc", escapedFilename);
        }
    }
}
