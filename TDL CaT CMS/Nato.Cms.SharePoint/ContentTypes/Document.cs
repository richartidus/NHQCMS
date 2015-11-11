namespace Nato.Cms.SharePoint.ContentTypes
{
    /// <summary>
    /// Represents a document within SharePoint.
    /// </summary>
    public abstract class Document : SharePointContentType
    {
        /// <summary>
        /// The title of the document (not the file name).
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Represents a document file within SharePoint.
        /// </summary>
        /// <param name="contentTypeId">The ID of the content type that inherits this content type.</param>
        protected Document(string contentTypeId) : base(contentTypeId) { }
    }
}
