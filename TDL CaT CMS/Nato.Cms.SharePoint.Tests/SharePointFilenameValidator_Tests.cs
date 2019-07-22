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

        /// <summary>
        /// Ensures invalid filename endings are removed from the filename.
        /// </summary>
        [TestMethod]
        public void GetValidFilename_RemovesInvalidFilenameEndings_Test()
        {
            var invalidFilenamesEndings = new[]
{
                ".files",
                "_files",
                "-Dateien",
                "_fichiers",
                "_bestanden",
                "_file",
                "_archivos",
                "-filer",
                "_tiedostot",
                "_pliki",
                "_soubory",
                "_elemei",
                "_ficheiros",
                "_arquivos",
                "_dosyalar",
                "_datoteke",
                "_fitxers",
                "_failid",
                "_fails",
                "_bylos",
                "_fajlovi",
                "_fitxategiak"
            };

            foreach (var ending in invalidFilenamesEndings)
            {
                var invalidEnding = $"InvalidFilename{ending}.doc";

                var escapedFilename = SharePointFilenameValidator.GetValidSharePointFilename(invalidEnding);

                Assert.AreEqual(_escapedFileName, escapedFilename);
            }
        }
    }
}
