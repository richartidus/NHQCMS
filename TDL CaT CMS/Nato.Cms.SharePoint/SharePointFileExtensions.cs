using System.IO;
using Microsoft.SharePoint.Client;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Extensions for SharePoint files.
    /// </summary>
    public static class SharePointFileExtensions
    {
        /// <summary>
        /// Checks to see if the SP server can convert the file to a PDF document.
        /// </summary>
        /// <param name="file">The file to check to see if it can be converted.</param>
        /// <returns>True if file can be converted, false otherwise.</returns>
        public static bool ConvertsToPdf(this File file)
        {
            return WasValidator.CanConvertFile(file);
        }

        /// <summary>
        /// Loads a remote SharePoint <see cref="File"/> contents to local memory via a <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="file">File to load.</param>
        /// <returns>Local stream containing binary data of the pass</returns>
        public static MemoryStream LoadToMemoryStream(this File file)
        {
            var remoteFileStream = file.OpenBinaryStream();
            file.Context.Load(file);
            file.Context.ExecuteQuery();

            var localStream = new MemoryStream();
            remoteFileStream.Value.CopyTo(localStream);

            return localStream;
        }

        /// <summary>
        /// Saves a local <see cref="MemoryStream"/> to an existing SharePoint <see cref="File"/>.
        /// </summary>
        /// <param name="file">File to update with new stream.</param>
        /// <param name="stream">Stream to save to SharePoint.</param>
        public static void SaveBinary(this File file, MemoryStream stream)
        {
            // "Rewind" to ensure the whole stream is transferred.
            stream.Position = 0;

            var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = stream };

            file.SaveBinary(fileSaveInformation);
            file.Context.ExecuteQuery();
        }
    }
}
