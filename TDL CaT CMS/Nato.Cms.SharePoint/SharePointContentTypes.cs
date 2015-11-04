namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Contains SharePoint Content Types used by the CMS.
    /// </summary>
    public sealed class SharePointContentTypes
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        private readonly string m_contentTypeId;

        /// <summary>
        /// Content type for Working Papers.
        /// </summary>
        public static readonly SharePointContentTypes WORKING_PAPER =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF3006349C0E906D44376B9A4BF54E2DAEB4E");

        /// <summary>
        /// Content type for Information Papers.
        /// </summary>
        public static readonly SharePointContentTypes INFORMATION_PAPER =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF3008F782F8AD37442128CDEE94166427FDA");

        /// <summary>
        /// Content type for Change Proposals.
        /// </summary>
        public static readonly SharePointContentTypes CHANGE_PROPOSAL =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF300471F83D7744A4CEAAB493A23C4F6C944");

        /// <summary>
        /// Content type of Comment Sheets.
        /// </summary>
        public static readonly SharePointContentTypes COMMENT_SHEET =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF3004637D9AD934D44AE896B15AF4608E5EA");

        /// <summary>
        /// Content type of Documents.
        /// </summary>
        public static readonly SharePointContentTypes DOCUMENT_PAPER =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF300F2DDD9F294394FD9A03CF97C35BB20FD");

        /// <summary>
        /// Content type of Presentations.
        /// </summary>
        public static readonly SharePointContentTypes PRESENTATION =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF30036CA60F4D8564DDAAE51D7045688F76D");

        /// <summary>
        /// Content type of Notes.
        /// </summary>
        public static readonly SharePointContentTypes NOTE_DOCUMENT =
            new SharePointContentTypes("0x010100A4227B11226946D3AE103A1282F39DF30097BA8DFDF7E14BE4B87E7BFE01888217");

        /// <summary>
        /// Creates a new SharePoint Content Type.
        /// </summary>
        /// <param name="contentTypeId">The ID of the content type within SharePoint.</param>
        private SharePointContentTypes(string contentTypeId)
        {
            m_contentTypeId = contentTypeId;
        }

        /// <summary>
        /// Gets the ID of the Content Type within SharePoint.
        /// </summary>
        /// <returns>String ID of the content type within SharePoint.</returns>
        public string GetId()
        {
            return m_contentTypeId;
        }
    }
}
