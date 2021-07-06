using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The types of NATO Working Structure.
    /// </summary>
    public enum NatoWorkingStructureType
    {
        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "Unknown")]
        Unknown = 0,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "Additional Account Role")]
        AdditionalAccountRole = 1,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "Multinational Organisation")]
        MultinationalOrganisation = 2,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "Nation")]
        Nation = 3,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "NATO Agency")]
        NatoAgency = 4,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "NATO Body")]
        NatoBody = 5,

        /// <summary>
        /// Unknown NATO Working Structure Type.
        /// </summary>
        [Display(Name = "Support Staff")]
        SupportStaff = 6,
    }
}
