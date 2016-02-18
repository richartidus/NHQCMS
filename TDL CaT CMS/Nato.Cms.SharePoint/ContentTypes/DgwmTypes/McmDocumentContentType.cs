using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
    /// <summary>
    /// Represents a file that is a revision of an MCM document within SharePoint.
    /// </summary>
    public class McmDocumentContentType : DgwmRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x0101002CB337AF6B7D4E628A727A3A36DB9ABD00C63B4B0EBB30488BB8A8BECC83DD8427";

        /// <summary>
        /// Content type for a file that is a revision of an MCM document within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public McmDocumentContentType(File sharePointFile)
            : base(sharePointFile, CONTENT_TYPE_ID)
        {
        }

        /// <summary>
        /// The document number of the document.
        /// </summary>
        public string DocumentNumber
        {
            set { ListItemAllFields["DocumentNumber"] = value; }
        }

        /// <summary>
        /// References for the document.
        /// </summary>
        public string DocumentReferences
        {
            set { ListItemAllFields["DocumentReferences"] = value; }
        }

        /// <summary>
        /// The signature block shown at the bottom of the document.
        /// </summary>
        public string SignatureBlock
        {
            set { ListItemAllFields["SignatureBlock"] = value; }
        }

        /// <summary>
        /// Annexes of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            set { ListItemAllFields["DocumentAnnexes"] = value; }
        }

        /// <summary>
        /// Enclosures for the document.
        /// </summary>
        public string DocumentEnclosures
        {
            set { ListItemAllFields["DocumentEnclosures"] = value; }
        }

        /// <summary>
        /// List of addresses to receive a copy of the document.
        /// </summary>
        public string CopyTo
        {
            set { ListItemAllFields["CopyTo"] = value; }
        }

        /// <summary>
        /// The name of the action officer associated with the document.
        /// </summary>
        public string ActionOfficerName
        {
            set { ListItemAllFields["ActionOfficerName"] = value; }
        }
    }
}
