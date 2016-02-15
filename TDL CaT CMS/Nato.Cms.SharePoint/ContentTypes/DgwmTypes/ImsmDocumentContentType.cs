using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
    /// <summary>
    /// Represents a file that is a revision of an IMSM document within SharePoint.
    /// </summary>
    public class ImsmDocumentContentType : DgwmRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x0101002CB337AF6B7D4E628A727A3A36DB9ABD00D8B9F1F5CE3B4BBDBD6A7190D85B6695";

        /// <summary>
        /// Content type for a file that is a revision of an IMSM document within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public ImsmDocumentContentType(File sharePointFile)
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
        /// The name of the action officer associated with the document.
        /// </summary>
        public string ActionOfficerName
        {
            set { ListItemAllFields["ActionOfficerName"] = value; }
        }

        /// <summary>
        /// Addressee's of the document.
        /// </summary>
        public string Addressee
        {
            set { ListItemAllFields["Addressee"] = value; }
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
        /// Enclosures for the document.
        /// </summary>
        public string DocumentEnclosures
        {
            set { ListItemAllFields["DocumentEnclosures"] = value; }
        }

        /// <summary>
        /// Annexes of the document.
        /// </summary>
        public string DocumentAnnexes
        {
            set { ListItemAllFields["DocumentAnnexes"] = value; }
        }

        /// <summary>
        /// List of addresses to receive a copy of the document.
        /// </summary>
        public string CopyTo
        {
            set { ListItemAllFields["CopyTo"] = value; }
        }
    }
}
