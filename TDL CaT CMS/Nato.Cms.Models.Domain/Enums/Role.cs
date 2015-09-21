using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// The possible roles a user can have in a group.
    /// </summary>
    public enum Role
    {
        None = -1, //Used in auth filters for no specific role required to access action.
        Administrator = 0,
        Manager = 1,
        [ShowOnRequestAccessPage]
        [Display(Name = "Head of Delegation")]
        HeadOfDelegation = 2,
        [ShowOnRequestAccessPage]
        User = 3,
        [Display(Name = "Limited User")]
        LimitedUser = 4,
        [Display(Name = "Approved Partner")]
        ApprovedPartner = 5
    };
}
