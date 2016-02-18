using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// This base class contains properties relevant to both the Change Proposals
    /// and Documents search view.
    /// </summary>
    public class DocumentSearchBaseViewModel
    {
        /// <summary>
        /// The Id of the <see cref="Document"/> as found in the Database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Contains the date of the Documents latest revision.
        /// </summary>
        [DisplayName("Date Submitted")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? DateSubmitted { get; set; }

        /// <summary>
        /// The nation that owns/created the document.
        /// </summary>
        [DisplayName("Nation")]
        public string SubmittingNation { get; set; }

        /// <summary>
        /// The Meeting that the document was initially submitted at.
        /// </summary>
        [DisplayName("Meeting")]
        public int MeetingSubmittedAtId { get; set; }

        /// <summary>
        /// The number of the <see cref="Meeting"/>.
        /// </summary>
        [DisplayName("Meeting Number")]
        public int MeetingNumber { get; set; }

        /// <summary>
        /// The classification of the Document.
        /// </summary>
        public string Classification { get; set; }

        /// <summary>
        /// The Title of the Document.
        /// </summary>
        public string Title { get; set; }
    }
}
