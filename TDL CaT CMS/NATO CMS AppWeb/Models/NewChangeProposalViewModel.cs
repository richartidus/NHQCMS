using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used on the NewWorkingPaper view.
    /// </summary>
    public class NewChangeProposalViewModel : NewWorkingInformationPaperViewModel
    {
        /// <summary>
        /// Whether the proposal is a single or multi-link.
        /// </summary>
        [Required]
        public string Type { get; set; }
    }
}