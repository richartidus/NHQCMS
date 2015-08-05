using System.ComponentModel;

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
        public string DateSubmitted { get; set; }

        /// <summary>
        /// The nation that owns/created the document.
        /// </summary>
        [DisplayName("Nation")]
        public string SubmittingNation { get; set; }

        /// <summary>
        /// The Meeting that the document was initially submitted at.
        /// </summary>
        [DisplayName("Meeting")]
        public int MeetingSubmittedAt { get; set; }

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
