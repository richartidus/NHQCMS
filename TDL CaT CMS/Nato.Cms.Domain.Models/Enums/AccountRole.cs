using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Attributes.AccountRole;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The possible roles an <see cref="Account"/> can have in a group.
    /// </summary>
    public enum AccountRole
    {
        /// <summary>
        /// Indicates that the <see cref="Account"/> is an Administrator for their group.
        /// </summary>
        [Display(Name = "Administrator")]
        Administrator = 0,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Group Manager for their group.
        /// </summary>
        [Display(Name = "Group Manager")]
        GroupManager = 1,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Head of Delegation for their group.
        /// </summary>
        [Display(Name = "Head of Delegation")]
        HeadOfDelegation = 2,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a User for their group.
        /// </summary>
        [Display(Name = "User")]
        User = 3,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Chairperson for their group.
        /// </summary>
        [Display(Name = "Chairperson")]
        [AdditionalRole]
        Chairperson = 4
    }
}
