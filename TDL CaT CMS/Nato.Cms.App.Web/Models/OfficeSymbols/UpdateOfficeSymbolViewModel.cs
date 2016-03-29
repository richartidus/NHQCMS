using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for updating a <see cref="OfficeSymbol"/>.
    /// </summary>
    public class UpdateOfficeSymbolViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficeSymbolViewModel"/> class.
        /// </summary>
        /// <param name="officeSymbol">Domain model being updated.</param>
        public UpdateOfficeSymbolViewModel(OfficeSymbol officeSymbol)
        {
            Id = officeSymbol.Id;
            Name = officeSymbol.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficeSymbolViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public UpdateOfficeSymbolViewModel()
        {
        }

        /// <summary>
        /// Gets or sets database ID of the symbol to update.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets name of the symbol to update.
        /// </summary>
        [Required]
        [MaxLength(
            OfficeSymbol.NameMaxLength,
            ErrorMessage = "{0} cannot exceed {1} characters.")]
        [RegularExpression(
            CommonRegex.UppercaseAlphaNumericHyphenAmpersandExpression,
            ErrorMessage = "{0} may only contain upper case letters, numbers, hyphens and ampersands.")]
        public string Name { get; set; }

        /// <summary>
        /// Converts the view model to a domain model.
        /// </summary>
        /// <returns>Domain model for the view model.</returns>
        public OfficeSymbol ToDomainModel()
        {
            return new OfficeSymbol(Name, Id);
        }
    }
}
