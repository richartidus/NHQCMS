using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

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
        [MaxLength(NatoWorkingStructureEntity.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(
            SupportStaff.NameCharactersRegex,
            ErrorMessage = "Name can only contain letters, numbers, spaces, /, - and &.")]
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation for the Support Staff group.
        /// </summary>
        [Required]
        [StringLength(SupportStaff.AbbreviationLength, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        [RegularExpression(
            SupportStaff.AbbreviationCharactersRegex,
            ErrorMessage = "Abbreviation can only contain upper case characters and numbers.")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Converts the view model to a <see cref="SupportStaff"/> domain model.
        /// </summary>
        /// <returns>Domain model representation of view model.</returns>
        public SupportStaff ToDomainModel()
        {
            return new SupportStaff(Name, Abbreviation, Id);
        }
    }
}
