using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// The possible roles a user can have in a group.
    /// </summary>
    public enum Role
    {
        //TODO: Remove None option once new permission attribute has been implemented.
        None = -1, //Used in auth filters for no specific role required to access action.

        Administrator = 0,

        [Display(Name = "Group Manager")]
        GroupManager = 1,

        [ShowOnRequestAccessPage]
        [Display(Name = "Head of Delegation")]
        NatoHeadOfDelegation = 2,

        [ShowOnRequestAccessPage]
        [Display(Name = "User")]
        NatoUser = 3,

        [Display(Name = "Limited Head of Delegation")]
        LimitedHeadOfDelegation = 4,

        [Display(Name = "Limited User")]
        LimitedUser = 5,

        [Display(Name = "Industry")]
        Industry = 6
    };

    /// <summary>
    /// The possible roles that a user can have, in a cms-wide scope.
    /// </summary>
    public enum CmsGlobalRole
    {
        [Display(Name = "Deputy Director")]
        DeputyDirector = 0,

        /// <summary>
        /// Only one user can be associated to this role
        /// </summary>
        [Display(Name = "National Co Vice Chairman")]
        NationalCoViceChairman = 1,

        /// <summary>
        /// Only one user can be associated to this role
        /// </summary>
        [Display(Name = "Director")]
        Director = 2,

        /// <summary>
        /// Allows multiple users to have the role
        /// </summary>
        [Display(Name = "iHub Publishing")]
        iHubPublishing = 3
    };
}
