using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Comment Sheet within SharePoint.
    /// </summary>
    public class CommentSheetContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x010100A4227B11226946D3AE103A1282F39DF3004637D9AD934D44AE896B15AF4608E5EA";

        /// <summary>
        /// Content type for a file that is a revision of a Comment Sheet within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public CommentSheetContentType(File sharePointFile)
            : base(sharePointFile, CONTENT_TYPE_ID)
        {
        }
    }
}
