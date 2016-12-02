using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Document Paper within SharePoint.
    /// </summary>
    public class GeneralDocumentContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string ContentTypeId =
            "0x010100A4227B11226946D3AE103A1282F39DF300F2DDD9F294394FD9A03CF97C35BB20FD";

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentContentType"/> class.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public GeneralDocumentContentType(File sharePointFile)
            : base(sharePointFile, ContentTypeId)
        {
        }
    }
}
