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
        /// The expected filename after SharepointFilenameValidator normalises the provided filename.
        /// </summary>
        private readonly string _escapedFileName = "InvalidFilename.doc";

        /// <summary>
        /// Ensures that ~ are replaced in a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_EscapesTilde_Test()
        {
            const string INVALID_FILENAME = "Invalid~Filename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }

        /// <summary>
        /// Ensures that # are replaced in a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_EscapesNumberSign_Test()
        {
            const string INVALID_FILENAME = "Invalid#Filename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }

        /// <summary>
        /// Ensures prepended underscores are removed from a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_RemovesPrependedUnderscore_Test()
        {
            const string INVALID_FILENAME = "____InvalidFilename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }

        /// <summary>
        /// Ensures prepended periods are removed from a filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_RemovePrependedPeriods_Test()
        {
            const string INVALID_FILENAME = "......InvalidFilename.doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }

        /// <summary>
        /// Ensures additional periods are removed from declared file type.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_RemovesAdditionalPeriodsFromFileType_Test()
        {
            const string INVALID_FILENAME = "InvalidFilename..doc";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }

        /// <summary>
        /// Ensures trailing periods are removed from filenames.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_RemovesTrailingPeriodFromFilename_Test()
        {
            const string INVALID_FILENAME = "InvalidFilename.doc.";

            var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(INVALID_FILENAME);

            Assert.AreEqual(_escapedFileName, escapedFilename);
        }
    }
}
