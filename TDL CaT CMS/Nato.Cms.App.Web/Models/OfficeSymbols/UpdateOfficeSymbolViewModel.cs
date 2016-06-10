using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for updating a <see cref="OfficeSymbol"/>.
    /// </summary>
    public class UpdateOfficeSymbolViewModel
    {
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
        /// Gets or sets the <see cref="OfficeSymbol.NatoAgencies"/> associated with the symbol.
        /// </summary>
        [DisplayName("Associated NATO Organisations")]
        public MultipleChoiceSelectListModel NatoAgencies { get; set; }
            = new MultipleChoiceSelectListModel();
    }
}
