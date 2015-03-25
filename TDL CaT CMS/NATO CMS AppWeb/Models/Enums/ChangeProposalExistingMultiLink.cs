using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Enums
{
    /// <summary>
    /// Whether a change proposal is creating a new multi link or using an existing one.
    /// </summary>
    public enum ChangeProposalExistingMultiLink
    {
        [Display(Name = "New Multi Link")]
        New = 1,
        [Display(Name = "Existing Multi Link")]
        Existing = 2
    }
}