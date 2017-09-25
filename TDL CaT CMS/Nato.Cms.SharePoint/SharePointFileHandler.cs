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
                    Overwrite = true,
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
                        // Don't know what this error is, re-throw it.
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
        /// Deletes a <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to delete.</param>
        public void DeleteFile(SharePointFile file)
        {
            file.DeleteObject();
            file.Context.ExecuteQuery();
        }

        /// <summary>
        /// Gets the <see cref="SharePointFile"/> details.
        /// </summary>
        /// <param name="ownerWeb">The site <see cref="Web"/> that the <see cref="SharePointFile"/> is located within.</param>
        /// <param name="fileRelativeUrl">The relative URL to the <see cref="SharePointFile"/>.</param>
        /// <returns>The <see cref="SharePointFile"/> details.</returns>
        public SharePointFile GetDetails(Web ownerWeb, string fileRelativeUrl)
        {
            var file = ownerWeb.GetFileByServerRelativeUrl(fileRelativeUrl);
            _context.Load(file);
            _context.ExecuteQuery();

            return file;
        }

        /// <summary>
        /// Gets a <see cref="SharePointFile"/> stream.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to fetch.</param>
        /// <returns>The <see cref="SharePointFile"/> stream.</returns>
        public Stream GetStream(SharePointFile file)
        {
            // Fetch the file stream from SharePoint.
            var streamResult = file.OpenBinaryStream();
            _context.ExecuteQuery();

            // Return the file stream from the result.
            return streamResult.Value;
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

        /// <summary>
        /// Checks out a <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to check out.</param>
        public void CheckOut(SharePointFile file)
        {
            file.CheckOut();
            _context.ExecuteQuery();
        }

        /// <summary>
        /// Discards the check out of the <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to discard check out.</param>
        public void CheckOutDiscard(SharePointFile file)
        {
            file.UndoCheckOut();
            _context.ExecuteQuery();
        }

        /// <summary>
        /// Gets the <see cref="User"/> that has the <see cref="SharePointFile"/> checked out.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to lookup.</param>
        /// <returns>The <see cref="User"/> that has the <see cref="SharePointFile"/> checked out, or return null when checked out.</returns>
        public User GetCheckedOutUser(SharePointFile file)
        {
            var user = default(User);

            // Check whether the file is checked out.
            if (file.CheckOutType != CheckOutType.None)
            {
                // Fetch the checked out user.
                user = file.CheckedOutByUser;
                _context.Load(user);
                _context.ExecuteQuery();
            }

            return user;
        }

        /// <summary>
        /// Sets the content type of a <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to update.</param>
        /// <param name="contentTypeId">The content type identifier to use.</param>
        public void SetContentType(SharePointFile file, string contentTypeId)
        {
            // Ensure the SharePoint file details are loaded.
            _context.Load(file);
            _context.ExecuteQuery();

            // Set the content type identifier.
            file.ListItemAllFields["ContentTypeId"] = contentTypeId;
            file.ListItemAllFields.Update();
            _context.ExecuteQuery();
        }

        /// <summary>
        /// Updates the name of a <see cref="SharePointFile"/>.
        /// </summary>
        /// <param name="file">The <see cref="SharePointFile"/> to update the name for. </param>
        /// <param name="fileName">The name of the file to update with.</param>
        public void UpdateName(SharePointFile file, string fileName)
        {
            _context.Load(file.ListItemAllFields);
            _context.ExecuteQuery();

            var validFileName = SharePointFilenameValidator.GetValidSharePointFilename(fileName);
            file.MoveTo($"{file.ListItemAllFields["FileDirRef"]}/{validFileName}", MoveOperations.Overwrite);
            _context.ExecuteQuery();
        }

        /// <summary>
        /// Moves a file to a new URL.
        /// </summary>
        /// <param name="file">File to move.</param>
        /// <param name="targetUrl">Server relative URL to move file to (including file name).</param>
        public void MoveFile(SharePointFile file, string targetUrl)
        {
            // Ensure file is loaded before moving.
            _context.Load(file);
            _context.ExecuteQuery();

            file.MoveTo(targetUrl, MoveOperations.None);
            _context.ExecuteQuery();
        }
    }
}
