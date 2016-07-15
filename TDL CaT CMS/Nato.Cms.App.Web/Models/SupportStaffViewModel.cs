using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for <see cref="SupportStaff"/>.
    /// </summary>
    public class SupportStaffViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffViewModel"/> class.
        /// </summary>
        /// <param name="supportStaff">Entity the model represents.</param>
        public SupportStaffViewModel(SupportStaff supportStaff)
        {
            Id = supportStaff.Id;
            Name = supportStaff.Name;
            Abbreviation = supportStaff.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public SupportStaffViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID for the <see cref="SupportStaff"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="SupportStaff"/>.
        /// </summary>
        [Required]
        [MaxLength(NatoWorkingStructureEntity.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
        [RegularExpression(
            SupportStaff.NameCharactersRegex,
            ErrorMessage = "Name can only contain letters, numbers, spaces, /, - and &.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the <see cref="SupportStaff"/>.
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
