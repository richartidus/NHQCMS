using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    [Bind(Include = "ChangeProposalNumber")]
    public class CheckableListTableChangeProposalExtensionViewModel : CheckableListTableViewModel
    {
        /// <summary>
        /// Gets or sets the Change Proposal Number text to be shown as text next to the Checkbox
        /// </summary>
        [DisplayName("Change Proposal Number")]
        public string ChangeProposalNumber { get; set; }

        /// <summary>
        /// Gets or sets the Document Section text to be shown as text next to the Checkbox
        /// </summary>
        [DisplayName("Section")]
        public string DocumentSection { get; set; }
    }
}
