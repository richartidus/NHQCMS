using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint.Exceptions;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Handles working with files on the SharePoint server.
    /// </summary>
    public class SharePointFileHandler
    {
        /// <summary>
        /// Context to use when working with SharePoint.
        /// </summary>
        private readonly ClientContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointFileHandler"/> class.
        /// </summary>
        /// <param name="context">The context to execute operations as.</param>
        public SharePointFileHandler(ClientContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates a new <see cref="SharePointFile"/> in a SharePoint <see cref="List"/> with the provided <see cref="Stream"/> contents.
        /// </summary>
        /// <param name="list">The <see cref="List"/> to create the <see cref="SharePointFile"/> in.</param>
        /// <param name="fileStream">The <see cref="Stream"/> to store.</param>
        /// <param name="fileName">The file name to use.</param>
        /// <returns>The <see cref="SharePointFile"/> stored.</returns>
        public SharePointFile CreateFile(List list, Stream fileStream, string fileName)
        {
            var createdFile = default(SharePointFile);

            try
            {
                // Copy file stream to memory stream.
                var editableStream = new MemoryStream((int)fileStream.Length);
                fileStream.CopyTo(editableStream);
                fileStream.Dispose();
                editableStream.Position = 0;

                // Form the file creation object to send the SharePoint.
                var fileCreationInformation = new FileCreationInformation
                {
                    ContentStream = editableStream,
                    Overwrite = false,
                    Url = SharePointFilenameValidator.GetValidSharePointFilename(fileName)
                };

                // Create the file in the list and ensure it is checked out.
                createdFile = list.RootFolder.Files.Add(fileCreationInformation);
                createdFile.CheckOut();
                _context.ExecuteQuery();
            }
            catch (ServerException serverException)
            {
                switch (serverException.ServerErrorCode)
                {
                    case ClientErrorCodes.DocAlreadyExists:
                        throw new DocumentAlreadyExistsException(serverException);
                    default:
                        // Don't know what this error is, rethrow it.
                        throw;
                }
            }

            return createdFile;
        }

        /// <summary>
        /// Updates a <see cref="SharePointFile"/> with the provided <see cref="Stream"/> contents.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to update.</param>
        /// <param name="fileStream">The <see cref="Stream"/> to store.</param>
        public void UpdateFile(SharePointFile file, Stream fileStream)
        {
            // Copy file stream to memory stream.
            var editableStream = new MemoryStream((int)fileStream.Length);
            fileStream.CopyTo(editableStream);
            fileStream.Dispose();
            editableStream.Position = 0;

            // Form the file save object to send the SharePoint.
            var fileSaveInformation = new FileSaveBinaryInformation
            {
                ContentStream = editableStream
            };

            // Update the file.
            file.SaveBinary(fileSaveInformation);
            file.Context.ExecuteQuery();
        }

        /// <summary>
        /// Checks in a <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to check in.</param>
        /// <param name="comment">The check in comment.</param>
        public void CheckIn(SharePointFile file, string comment)
        {
            file.CheckIn(comment, CheckinType.MajorCheckIn);
            _context.ExecuteQuery();
        }
    }
}
