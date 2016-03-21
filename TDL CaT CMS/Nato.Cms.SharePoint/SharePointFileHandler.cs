using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint.Exceptions;
using File = Microsoft.SharePoint.Client.File;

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
        /// Creates a file in a SharePoint list.
        /// </summary>
        /// <param name="list">The list to store the file in.</param>
        /// <param name="fileName">The file name to use in the URL.</param>
        /// <param name="stream">The contents of the file being created.</param>
        /// <returns>The SharePoint file created.</returns>
        public File StoreFileInList(List list, string fileName, Stream stream)
        {
            stream.Position = 0;
            var fileCreationInformation = new FileCreationInformation
            {
                ContentStream = stream,
                Overwrite = false,
                Url = SharePointFilenameValidator.GetValidSharePointFilename(fileName)
            };

            var createdFile = list.RootFolder.Files.Add(fileCreationInformation);

            try
            {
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
    }
}
