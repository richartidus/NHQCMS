using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Information Paper (Spreadsheet) within SharePoint.
    /// </summary>
    public class InformationPaperSpreadsheetContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x010100A4227B11226946D3AE103A1282F39DF3008F782F8AD37442128CDEE94166427FDA00523BE7C7802F4578BF8EE61BAD0AA757";

        /// <summary>
        /// Content type for a file that is a revision of a Information Paper (Spreadsheet) within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public InformationPaperSpreadsheetContentType(File sharePointFile)
            : base(sharePointFile, CONTENT_TYPE_ID)
        {
        }
    }
}
