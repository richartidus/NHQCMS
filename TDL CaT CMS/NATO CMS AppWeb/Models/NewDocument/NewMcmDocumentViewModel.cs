using Nato.Cms.Models.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model for creating new MCM documents.
    /// </summary>
    public class NewMcmDocumentViewModel : NewDocumentViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the substucture the document targets.
        /// </summary>
        [Required]
        public int SourceSubstructureId { get; set; }

        /// <summary>
        /// Gets or sets the document number to generate the document with.
        /// </summary>
        [Required]
        [Display(Name = "Document Number")]
        [RegularExpression(
            CommonRegex.UPPERCASE_ALPHA_NUMERIC_HYPHEN_REGULAR_EXPRESSION,
            ErrorMessage = "Document number can only contain upper case letters, numbers and hyphens.")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the year of the document.
        /// </summary>
        [Required]
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the selected action officer.
        /// </summary>
        [Required]
        [DisplayName("Action Officer")]
        public int? ActionOfficerId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether French translation is required.
        /// </summary>
        [Required]
        [DisplayName("French")]
        public bool? FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets remarks made by the originator.
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a list of available action officers.
        /// </summary>
        public SelectList ActionOfficers { get; set; }

        /// <summary>
        /// Gets or sets a list of valid years the user can select from.
        /// </summary>
        public SelectList ValidYears { get; set; }

        /// <summary>
        /// Gets a list of options for the <see cref="FrenchTranslationRequired"/> property.
        /// </summary>
        public SelectList FrenchTranslationRequiredSelectList => new SelectList(
            new[]
            {
                new SelectListItem { Text = "Required", Value = true.ToString() },
                new SelectListItem { Text = "Not Required", Value = false.ToString() }
            },
            "Value",
            "Text");
    }
}
