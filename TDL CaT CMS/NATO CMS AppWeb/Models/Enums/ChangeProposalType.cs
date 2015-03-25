using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Enums
{
    /// <summary>
    /// The link type of the change proposal.
    /// </summary>
    public enum ChangeProposalType
    {
        [Display(Name = "Single Link")]
        SingleLink = 1,
        [Display(Name = "Multi Link")]
        MultiLink = 2
    }
}