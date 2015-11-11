using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes
{
    /// <summary>
    /// Represents a document within SharePoint (not the same as the CMS Document type).
    /// </summary>
    public abstract class DocumentContentType : SharePointContentType
    {
        /// <summary>
        /// The SharePoint file that is in the instance of the content type.
        /// </summary>
        private readonly File m_sharePointFile;

        /// <summary>
        /// Gets the ListItemAllFields property of the SharePoint file.
        /// </summary>
        /// <remarks>
        /// If getting data from the content type this must first be loaded via the SharePoint context.
        /// If only setting data loading is not required.
        /// </remarks>
        protected ListItem ListItemAllFields
        {
            get { return m_sharePointFile.ListItemAllFields; }
        }

        /// <summary>
        /// The title of the document (not the file name).
        /// </summary>
        public string Title {
            get { return (string)ListItemAllFields["Title"]; }
            set { ListItemAllFields["Title"] = value; }
        }

        /// <summary>
        /// Immediately saves any changes to metadata to the SharePoint server.
        /// </summary>
        public void CommitChanges()
        {
            ListItemAllFields.Update();
            ListItemAllFields.Context.ExecuteQuery();
        }

        /// <summary>
        /// Represents a document file content type instance within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The SharePoint file that is in the instance of the content type.</param>
        /// <param name="contentTypeId">The ID of the content type that inherits this content type.</param>
        protected DocumentContentType(File sharePointFile, string contentTypeId) : base(contentTypeId)
        {
            m_sharePointFile = sharePointFile;
            ListItemAllFields["ContentTypeId"] = contentTypeId;
        }
    }
}
