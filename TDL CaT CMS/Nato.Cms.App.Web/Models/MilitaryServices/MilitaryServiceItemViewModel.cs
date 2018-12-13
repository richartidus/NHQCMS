using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MilitaryServices
{
    /// <summary>
    /// A view model for a <see cref="MilitaryService"/> entity.
    /// </summary>
    public class MilitaryServiceItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceItemViewModel"/> class.
        /// </summary>
        /// <param name="militaryService">Military service to construct view model from.</param>
        public MilitaryServiceItemViewModel(MilitaryService militaryService)
        {
            Id = militaryService.Id;
            Name = militaryService.Name;
            Abbreviation = militaryService.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceItemViewModel"/> class.
        /// </summary>
        public MilitaryServiceItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier for the view model.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the service.
        /// </summary>
        [Required]
        [RegularExpression(
            MilitaryService.NameRegex,
            ErrorMessage = "Name can only contain alphabetical characters and spaces.")]
        [MaxLength(MilitaryService.NameMaxLength, ErrorMessage = "Name cannot exceed {1} characters.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the service.
        /// </summary>
        [Required]
        [RegularExpression(
            MilitaryService.AbbreviationRegex,
            ErrorMessage = "Abbreviation is only allowed in upper-case alphabetical characters.")]
        [MinLength(MilitaryService.AbbreviationLength, ErrorMessage = "Abbreviation cannot be less than {1} characters.")]
        [MaxLength(MilitaryService.AbbreviationLength, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Convert this view model to it's corresponding domain model.
        /// </summary>
        /// <returns>Domain model.</returns>
        public MilitaryService ToDomainModel()
        {
            return new MilitaryService(Name, Abbreviation, Id) { };
        }
    }
}
