using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model used in the generation of a document whose number has already been produced by another system
    /// </summary>
    public class NewExternalImsDocumentViewModel : NewImsDocumentViewModel
    {
        /// <summary>
        /// Document number the external system has provided
        /// </summary>
        [Required]
        [Display(Name = "Document Number")]
        [RegularExpression(
            CommonRegex.UPPERCASE_ALPHA_NUMERIC_HYPHEN_REGULAR_EXPRESSION,
            ErrorMessage = "Document number can only contain upper case letters, numbers and hyphens.")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Tracks which type of model the user is generating.
        /// </summary>
        [Required]
        public NewExternalImsDocumentType NewDocumentType { get; set; }
    }
}
