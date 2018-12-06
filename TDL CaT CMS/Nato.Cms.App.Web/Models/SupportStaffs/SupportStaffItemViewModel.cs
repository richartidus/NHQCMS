using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.SupportStaffs
{
    /// <summary>
    /// View model for <see cref="SupportStaff"/>.
    /// </summary>
    public class SupportStaffItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffItemViewModel"/> class.
        /// </summary>
        /// <param name="supportStaff">Entity the model represents.</param>
        public SupportStaffItemViewModel(SupportStaff supportStaff)
        {
            Id = supportStaff.Id;
            Name = supportStaff.Name;
            Abbreviation = supportStaff.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffItemViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public SupportStaffItemViewModel()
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
        [MaxLength(DocumentOwner.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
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

        /// <summary>
        /// Return the view model as a <see cref="SupportStaff"/> domain model, using an existing <see cref="SupportStaff"/>.
        /// </summary>
        /// <param name="existingSupportStaff">The existing <see cref="SupportStaff"/> to use.</param>
        /// <returns><see cref="SupportStaff"/> domain model, constrcuted from the view model and the existing <see cref="SupportStaff"/>.</returns>
        public SupportStaff ToUpdatedDomainModel(SupportStaff existingSupportStaff)
        {
            existingSupportStaff.Name = Name;
            existingSupportStaff.Abbreviation = Abbreviation;

            return existingSupportStaff;
        }
    }
}
