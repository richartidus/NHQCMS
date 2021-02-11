using System.ComponentModel;
using Nato.Cms.App.Web.Models.Documents;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Specific view model belonging to the Change Proposal Search view.
    /// </summary>
    public class ChangeProposalSearchHitViewModel : DocumentSearchBaseViewModel
    {
        /// <summary>
        /// The change proposal number, looks similar to: SD-033-5501-ACO-M02.
        /// </summary>
        [DisplayName("Change Proposal number")]
        public string ChangeProposalNumber { get; set; }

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

        /// <summary>
        /// The <see cref="Section"/> that the Change Proposal Document has been voted to.
        /// </summary>
        public string Section { get; set; }
    }
}
