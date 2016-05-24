using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Attributes;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// The possible roles a user can have in a group.
    /// </summary>
    public enum Role
    {
        /// <summary>
        ///  Indicates that the user has no role.
        /// </summary>
        /// <remarks>Used in authorisation filters for no specific role required to access action.</remarks>
        /// TODO: Remove None option once new permission attribute has been implemented.
        [HideFromPermissionsMatrix]
        None = -1,

        /// <summary>
        /// Indicates that the user is an Administrator.
        /// </summary>
        Administrator = 0,

        /// <summary>
        /// Indicates that the user is a Group Manager for their group.
        /// </summary>
        [Display(Name = "Group Manager")]
        GroupManager = 1,

        /// <summary>
        /// Indicates that the user is a Head of Delegation for their group.
        /// </summary>
        [ShowOnRequestAccessPage]
        [Display(Name = "Head of Delegation")]
        NatoHeadOfDelegation = 2,

        /// <summary>
        /// Indicates that the user is a NATO User for their group.
        /// </summary>
        [ShowOnRequestAccessPage]
        [Display(Name = "User")]
        NatoUser = 3,

        /// <summary>
        /// Indicates that the user is a Limited Head of Delegation for their group.
        /// </summary>
        [Display(Name = "Limited Head of Delegation")]
        LimitedHeadOfDelegation = 4,

        /// <summary>
        /// Indicates that the user is a Limited User for their group.
        /// </summary>
        [Display(Name = "Limited User")]
        LimitedUser = 5,

        /// <summary>
        /// Indicates that the user is an Industry User for their group.
        /// </summary>
        [Display(Name = "Industry")]
        Industry = 6
    }
}
