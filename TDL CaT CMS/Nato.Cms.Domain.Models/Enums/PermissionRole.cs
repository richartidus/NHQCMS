using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The possible <see cref="Permission"/> roles.
    /// </summary>
    public enum PermissionRole
    {
        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for an Administrator account.
        /// </summary>
        [Display(Name = "Administrator")]
        Administrator = 0,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a Group Manager account.
        /// </summary>
        [Display(Name = "Group Manager")]
        GroupManager = 1,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a Head of Delegation (NATO) account.
        /// </summary>
        [Display(Name = "Head of Delegation")]
        HeadOfDelegation = 2,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a User (NATO, non-industry) account.
        /// </summary>
        [Display(Name = "User")]
        User = 3,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a Head of Delegation (non-NATO) account.
        /// </summary>
        [Display(Name = "Limited Head of Delegation")]
        LimitedHeadOfDelegation = 4,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a User (Nnon-ATO, non-industry) account.
        /// </summary>
        [Display(Name = "Limited User")]
        LimitedUser = 5,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a User (Industry) account.
        /// </summary>
        [Display(Name = "Industry")]
        Industry = 6,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a Chairperson account.
        /// </summary>
        [Display(Name = "Chairperson")]
        Chairperson = 7,

        /// <summary>
        /// Indicates that the <see cref="Permission"/> is for a ViceChairperson account.
        /// </summary>
        [Display(Name = "Vice-Chairperson")]
        ViceChairperson = 8
    }
}
