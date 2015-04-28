using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using SharePointTemplates.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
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
            OriginalFile = originalFile;
            if (!CanConvertFile(OriginalFile))
            {
                throw new UnsupportedFileTypeException(string.Format(
                    "Files with extension '{0}' are not supported.",
                    GetOriginalFileExtension()));
            }

            SyncConverter = GetSyncConverterWithUserToken(userToken);
        }

        /// <summary>
        /// Gets the URL of the folder containing the original SharePoint file.
        /// </summary>
        /// <returns>Site-relative URL to the folder containing the input file.</returns>
        public string GetOriginalFileFolderUrl()
        {
            return OriginalFile.ParentFolder.Url;
        }

        /// <summary>
        /// Gets the file name of the original file without the extension.
        /// </summary>
        /// <returns>File name of input file without extension.</returns>
        public string GetOriginalFileName()
        {
            return Path.GetFileNameWithoutExtension(OriginalFile.Name);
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
        /// Gets the URL for the input file if it is converted to PDF.
        /// </summary>
        /// <returns>URL of the file as a PDF stored in the same folder as the input file.</returns>
        public string GenerateUrlForPdf()
        {
            var pdfFileName = string.Format("{0}/{1}{2}",
                GetOriginalFileFolderUrl(),
                GetOriginalFileName(),
                GetPdfExtension());
            return pdfFileName;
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
        /// Gets the extension for PDF files.
        /// </summary>
        /// <returns>Extension for PDF files (including dot).</returns>
        public static string GetPdfExtension()
        {
            return ".pdf";
        }
    }
}
