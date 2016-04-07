using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the SupportStaff model.
    /// </summary>
    public class SupportStaffViewModel
    {
        /// <summary>
        /// Database ID for the SupportStaff.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the Support Staff group.
        /// </summary>
        [Required]
        [MaxLength(NatoWorkingStructureEntity.NAME_MAX_LENGTH, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(
            SupportStaff.ValidNameCharactersRegularExpression,
            ErrorMessage = "Name can only contain letters, numbers, spaces, /, - and &.")]
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation for the Support Staff group.
        /// </summary>
        [Required]
        [StringLength(SupportStaff.AbbreviationLength, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        [RegularExpression(
            SupportStaff.ValidAbbreviationCharactersRegularExpression,
            ErrorMessage = "Abbreviation can only contain upper case characters and numbers.")]
        public string Abbreviation { get; set; }
    }
}
