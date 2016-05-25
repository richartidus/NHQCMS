using Nato.Cms.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// A view model for a <see cref="MilitaryService"/> entity.
    /// </summary>
    public class MilitaryServiceViewModel
    {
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
            ErrorMessage = "Abbreviation is only allowed in uppercase alphabetical characters.")]
        [MinLength(MilitaryService.AbbreviationLength, ErrorMessage = "Abbreviation cannot be less than {1} characters.")]
        [MaxLength(MilitaryService.AbbreviationLength, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the view model is archived.
        /// </summary>
        public bool Archived { get; set; }

        /// <summary>
        /// Convert this view model to it's corresponding domain model.
        /// </summary>
        /// <returns>Domain model.</returns>
        public MilitaryService ToDomainModel()
        {
            return new MilitaryService(Name, Abbreviation, Id)
            {
                Archived = Archived
            };
        }
    }
}
