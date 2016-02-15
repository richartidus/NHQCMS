using System.IO;
using Microsoft.SharePoint.Client;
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
        private readonly ClientContext m_context;

        /// <summary>
        /// Creates a new instance of the SharePoint file handler.
        /// </summary>
        /// <param name="context">The context to execute operations as.</param>
        public SharePointFileHandler(ClientContext context)
        {
            m_context = context;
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
            m_context.ExecuteQuery();
            return createdFile;
        }
    }
}
