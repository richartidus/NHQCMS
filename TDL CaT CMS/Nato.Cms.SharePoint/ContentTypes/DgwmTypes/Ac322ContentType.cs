using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
    /// <summary>
    /// Represents a file that is a revision of an AC/322 document within SharePoint.
    /// </summary>
    public class Ac322ContentType : DgwmRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x0101002CB337AF6B7D4E628A727A3A36DB9ABD00809CAAD1C4E947A88A59371081FE1876";

        /// <summary>
        /// Content type for a file that is a revision of an AC/322 document within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public Ac322ContentType(File sharePointFile)
            : base(sharePointFile, CONTENT_TYPE_ID)
        {
        }

        /// <summary>
        /// The document number(s) of the document.
        /// </summary>
        public string DocumentNumbers
        {
            set { ListItemAllFields["DocumentNumbers"] = value; }
        }

        /// <summary>
        /// The group(s) of the document (shown in the header of the document).
        /// </summary>
        public string GroupIdentification
        {
            set { ListItemAllFields["GroupIdentification"] = value; }
        }

        /// <summary>
        /// The subject of the AC/322 document.
        /// </summary>
        public string DocumentSubject
        {
            set { ListItemAllFields["DocumentSubject"] = value; }
        }

        /// <summary>
        /// The signature shown in the header of the document.
        /// </summary>
        public string SignatureHeader
        {
            set { ListItemAllFields["SignatureHeader"] = value; }
        }

        /// <summary>
        /// The signature block shown at the bottom of the document.
        /// </summary>
        public string SignatureBlock
        {
            set { ListItemAllFields["SignatureBlock"] = value; }
        }

        /// <summary>
        /// The name of the action officer associated with the document.
        /// </summary>
        public string ActionOfficerName
        {
            set { ListItemAllFields["ActionOfficerName"] = value; }
        }

        /// <summary>
        /// The language the document was originally in.
        /// </summary>
        public string OriginalLanguage
        {
            set { ListItemAllFields["OriginalLanguage"] = value; }
        }

        /// <summary>
        /// The type of AC/322 document.
        /// </summary>
        public string Ac322DocumentType
        {
            set { ListItemAllFields["Ac322DocumentType"] = value; }
        }

        /// <summary>
        /// The header logo used on the AC/322 document.
        /// </summary>
        public string HeaderLogo
        {
            set { ListItemAllFields["HeaderLogo"] = value; }
        }
    }
}
