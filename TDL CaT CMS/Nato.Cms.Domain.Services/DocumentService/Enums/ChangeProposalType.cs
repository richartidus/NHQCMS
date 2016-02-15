using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// The link type of the change proposal.
    /// </summary>
    public enum ChangeProposalType
    {
        [Display(Name = "Single Document")]
        SingleLink = 1, 

        [Display(Name = "Multi Document")]
        MultiLink = 2
    }
}
