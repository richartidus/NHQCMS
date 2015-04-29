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
        /// Returns the Web at the base of the SharePoint site in the client context.
        /// </summary>
        /// <returns>Web of the main top-level web of the client context.</returns>
        public Web GetBaseWeb()
        {
            var baseWeb = LoadClientObject(m_context.Web);
            return baseWeb;
        }

        /// <summary>
        /// Loads a ClientObject from SharePoint and immediately executes the query.
        /// </summary>
        /// <typeparam name="T">Type of the ClientObject to load.</typeparam>
        /// <param name="clientObject">The client object to load.</param>
        /// <returns>The loaded client object.</returns>
        private T LoadClientObject<T>(T clientObject)
            where T : ClientObject
        {
            m_context.Load(clientObject);
            m_context.ExecuteQuery();

            return clientObject;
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
            var fileCreationInformation = new FileCreationInformation
            {
                ContentStream = stream,
                Overwrite = false,
                Url = SharePointHelper.GetUrlOfString(fileName)
            };

            var createdFile = list.RootFolder.Files.Add(fileCreationInformation);
            m_context.ExecuteQuery();
            return createdFile;
        }
    }
}
