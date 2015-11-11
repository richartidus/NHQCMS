namespace Nato.Cms.SharePoint.ContentTypes
{
    /// <summary>
    /// Base content type properties that all SharePoint content types must contain.
    /// </summary>
    public abstract class SharePointContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        private string m_contentTypeId;

        /// <summary>
        /// Create a new SharePointContentType.
        /// </summary>
        /// <param name="contentTypeId">The SharePoint ID of the content type.</param>
        protected SharePointContentType(string contentTypeId)
        {
            m_contentTypeId = contentTypeId;
        }
    }
}
