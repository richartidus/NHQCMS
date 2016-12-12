using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The possible additional roles an <see cref="Account"/> can have in a group.
    /// </summary>
    public enum AdditionalRole
    {
        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Chairperson for their group.
        /// </summary>
        [Display(Name = "Chairperson")]
        Chairperson = 1,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Vice-Chairperson for their group.
        /// </summary>
        [Display(Name = "Vice-Chairperson")]
        ViceChairperson = 2,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Co-Chairperson for their group.
        /// </summary>
        [Display(Name = "Co-Chairperson")]
        CoChairperson = 3,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Co-Vice-Chairperson for their group.
        /// </summary>
        [Display(Name = "Co-Vice-Chairperson")]
        CoViceChairperson = 4,

        /// <summary>
        /// Indicates that the <see cref="Account"/> is a Secretary for their group.
        /// </summary>
        [Display(Name = "Secretary")]
        Secretary = 5
    }
}
