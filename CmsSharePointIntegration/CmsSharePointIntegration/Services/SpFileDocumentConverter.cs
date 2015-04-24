using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharePointTemplates.Services
{
    /// <summary>
    /// Class for converting SharePoint files that are documents to another document format.
    /// </summary>
    class SpFileDocumentConverter
    {
        /// <summary>
        /// Name of the Word Automation Services instance to use for conversions.
        /// </summary>
        private const string WORD_AUTOMATION_SERVICES_NAME = "Word Automation Services";

        /// <summary>
        /// The original SharePoint file to convert from.
        /// </summary>
        SPFile OriginalFile;

        /// <summary>
        /// The SyncConverter that will perform the conversions.
        /// </summary>
        SyncConverter SyncConverter;

        /// <summary>
        /// Creates a new document converter for the passed file.
        /// </summary>
        /// <param name="originalFile">The file to perform conversions from.</param>
        /// <param name="userToken">The user to run the conversions as.</param>
        /// <exception cref="UnsupportedFileTypeException">Thrown if original file type is unsupported.</exception>
        public SpFileDocumentConverter(SPFile originalFile, SPUserToken userToken)
        {
            if (ValidateSharePointFile(originalFile))
            {
                throw new UnsupportedFileTypeException(string.Format(
                    "Files with extension '{0}' are not supported.",
                    GetOriginalFileExtension()));
            }

            OriginalFile = originalFile;
            SyncConverter = GetSyncConverterWithUserToken(userToken);
        }

        /// <summary>
        /// Converts the original file to a PDF stored in a MemoryStream.
        /// </summary>
        /// <returns>MemoryStream containing the document as a PDF.</returns>
        public MemoryStream ConvertToPdf()
        {
            SyncConverter.Settings.OutputFormat = SaveFormat.PDF;

            var convertedStream = new MemoryStream();
            using (var originalFileStream = GetOriginalFileStream())
            {
                SyncConverter.Convert(originalFileStream, convertedStream);
            }

            return convertedStream;
        }

        /// <summary>
        /// Creates a new instance of SyncConverter that runs in the context of the passed user token.
        /// </summary>
        /// <param name="userToken">SharePoint user token to run the SyncConverter with.</param>
        /// <returns>Initialised instance of SyncConverter for passed token.</returns>
        private SyncConverter GetSyncConverterWithUserToken(SPUserToken userToken)
        {
            var syncConverter = new SyncConverter(WORD_AUTOMATION_SERVICES_NAME);

            syncConverter.UserToken = userToken;

            return syncConverter;
        }

        /// <summary>
        /// Gets the extension from the name of the original file.
        /// </summary>
        /// <returns>Extension from the input file (including the dot).</returns>
        private string GetOriginalFileExtension()
        {
            return GetExtension(OriginalFile.Name);
        }

        /// <summary>
        /// Gets the binary stream for the input file.
        /// </summary>
        /// <returns>Binary stream of the input SharePoint file.</returns>
        private Stream GetOriginalFileStream()
        {
            return OriginalFile.OpenBinaryStream();
        }

        /// <summary>
        /// Checks if the passed SharePoint file can be converted via Word Automation Services.
        /// </summary>
        /// <param name="file">The file to convert from.</param>
        /// <returns>True if file type is supported, false otherwise.</returns>
        public static bool ValidateSharePointFile(SPFile file)
        {
            var extension = GetExtension(file.Name);

            return !GetSupportedInputExtensions().Contains(extension);
        }

        /// <summary>
        /// Gets the extension from a file name / path.
        /// </summary>
        /// <param name="path">The file name or path to get the extension from.</param>
        /// <returns>Extension from path with the dot. Null if no extension.</returns>
        private static string GetExtension(string path)
        {
            return Path.GetExtension(path);
        }

        /// <summary>
        /// Gets an enumerable of file types that SyncConverter can open.
        /// </summary>
        /// <returns>List of strings containing supported SyncConverter extensions.</returns>
        private static IEnumerable<string> GetSupportedInputExtensions()
        {
            //Supported extensions based on list at:
            //https://msdn.microsoft.com/en-us/library/office/ee558830%28v=office.14%29.aspx

            var supportedExtensions = new List<string>
            {
                ".docx", ".docm", ".dotx", ".dotm", //Open XML File Format documents
                ".doc", ".dot",                     //Word 97-2003 documents
                ".rtf",                             //Rich Text Format files
                ".mht", ".mhtml",                   //Single File Web Pages
                ".xml"                              //Word 2003 XML Documents & Word XML Document
            };

            return supportedExtensions;
        }
    }
}
