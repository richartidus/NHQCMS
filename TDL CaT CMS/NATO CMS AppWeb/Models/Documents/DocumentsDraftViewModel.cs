using Microsoft.SharePoint.Client;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for display draft details for a document.
    /// </summary>
    public class DocumentsDraftViewModel
    {
        /// <summary>
        /// ID of the document the draft is within.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Whether the draft has an electronic copy stored within SharePoint.
        /// </summary>
        public bool SharePointFileExists { get; set; }

        /// <summary>
        /// The type of checkout the draft file has.
        /// </summary>
        public CheckOutType CheckOutType { get; set; }

        /// <summary>
        /// Whether the file is checked out to the current user or not.
        /// </summary>
        public bool CheckedOutToCurrentUser { get; set; }

        /// <summary>
        /// The CMS ID of the user the file is checked out to.
        /// </summary>
        public int CheckedOutToCmsId { get; set; }

        /// <summary>
        /// The full name of the user the file is checked out to.
        /// </summary>
        public string CheckedOutTo { get; set; }
    }
}