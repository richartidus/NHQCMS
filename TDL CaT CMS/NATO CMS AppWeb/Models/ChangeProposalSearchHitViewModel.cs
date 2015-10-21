using Nato.Cms.App.Web.Models.Documents;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Specific view model belonging to the Change Proposal Search view.
    /// </summary>
    public class ChangeProposalSearchHitViewModel : DocumentSearchBaseViewModel
    {
        /// <summary>
        /// The change proposal number, looks similar to: SL-033-5501-ACO-M02.
        /// </summary>
        [DisplayName("Change Proposal number")]
        public string ChangeProposalNumber { get; set; }

        /// <summary>
        /// The <see cref="Section"/> that the Change Proposal Document has been voted to.
        /// </summary>
        public string Section { get; set; }
    }
}
