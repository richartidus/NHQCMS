using System.ComponentModel;
using Nato.Cms.App.Web.Models.Documents;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains display data on a document that matched the search criteria
    /// </summary>
    public class MeetingDocumentSearchHitViewModel : DocumentSearchBaseViewModel
    {
        /// <summary>
        /// Gets or sets the unique document number for the document.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the type of document.
        /// </summary>
        [DisplayName("Document Type")]
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the Meeting that the document was initially submitted at.
        /// </summary>
        [DisplayName("Meeting")]
        public int MeetingSubmittedAtId { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="Meeting"/>.
        /// </summary>
        [DisplayName("Meeting Number")]
        public int MeetingNumber { get; set; }
    }
}
