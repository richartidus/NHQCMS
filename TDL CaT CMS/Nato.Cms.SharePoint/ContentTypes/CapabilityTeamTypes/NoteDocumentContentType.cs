using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Note Document within SharePoint.
    /// </summary>
    public class NoteDocumentContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x010100A4227B11226946D3AE103A1282F39DF30097BA8DFDF7E14BE4B87E7BFE01888217";

        /// <summary>
        /// Content type for a file that is a revision of a Note Document within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public NoteDocumentContentType(File sharePointFile)
            : base(sharePointFile, CONTENT_TYPE_ID)
        {
        }
    }
}
