using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for creating a new <see cref="OfficeSymbol"/>.
    /// </summary>
    public class NewOfficeSymbolViewModel
    {
        /// <summary>
        /// Gets or sets the name of the new symbol.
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
        /// Gets or sets the <see cref="OfficeSymbol.NatoAgencies"/> associated with the symbol.
        /// </summary>
        public IEnumerable<CheckableListTableViewModel> NatoAgencies { get; set; }

        /// <summary>
        /// Converts the view model to a <see cref="OfficeSymbol"/> domain model.
        /// </summary>
        /// <returns>View model as a domain model.</returns>
        public OfficeSymbol ToDomainModel()
        {
            return new OfficeSymbol(Name);
        }
    }
}
