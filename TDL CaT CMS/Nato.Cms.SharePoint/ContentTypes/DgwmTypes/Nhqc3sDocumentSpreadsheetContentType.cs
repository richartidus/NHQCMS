using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
    /// <summary>
    /// Represents a file that is a revision of an NHQC3S document within SharePoint.
    /// </summary>
    public class Nhqc3sDocumentSpreadsheetContentType : DgwmRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x0101002CB337AF6B7D4E628A727A3A36DB9ABD00DCF6209AB4C54741969C642845E5D0CD00E1036B4725AE455FA5F184D1D3E55A71";

        /// <summary>
        /// Content type for a file that is a revision of an NHQC3S document within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public Nhqc3sDocumentSpreadsheetContentType(File sharePointFile)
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
        /// Person the document is to.
        /// </summary>
        public string DocumentTo
        {
            set { ListItemAllFields["DocumentTo"] = value; }
        }

        /// <summary>
        /// Person the document is from.
        /// </summary>
        public string DocumentFrom
        {
            set { ListItemAllFields["DocumentFrom"] = value; }
        }

        /// <summary>
        /// The subject of the document.
        /// </summary>
        public string DocumentSubject
        {
            set { ListItemAllFields["DocumentSubject"] = value; }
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
        /// Attachments of the document.
        /// </summary>
        public string DocumentAttachments
        {
            set { ListItemAllFields["DocumentAttachments"] = value; }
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
