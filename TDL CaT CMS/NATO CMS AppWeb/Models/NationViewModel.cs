using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a simplified model of the Nation domain object for use between controller and view
    /// </summary>
    public class NationViewModel
    {
        /// <summary>
        /// Database Id of the Nation
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the Nation
        /// </summary>
        [Required]
        [RegularExpression(
            NatoBody.VALID_NAME_CHARACTERS_REGULAR_EXPRESSION,
            ErrorMessage = "Nation name can only contain characters from the Latin alphabet and spaces")]
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation of the nation
        /// </summary>
        [Required]
        [StringLength(
            Nation.ABBREVIATION_LENGTH,
            ErrorMessage = "Invalid Abbreviation length",
            MinimumLength = Nation.ABBREVIATION_LENGTH)]
        [RegularExpression(
            Nation.VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION,
            ErrorMessage = "Abbreviation can only contain upper characters from the Latin alphabet")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Short Abbreviation of the nation
        /// </summary>
        [Required]
        [DisplayName("Short Abbreviation")]
        [StringLength(
            Nation.SHORT_ABBREVIATION_LENGTH,
            ErrorMessage = "Invalid short abbreviation length",
            MinimumLength = Nation.SHORT_ABBREVIATION_LENGTH)]
        [RegularExpression(
            Nation.VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION,
            ErrorMessage = "Short abbreviation can only contain upper characters from the Latin alphabet")]
        public string ShortAbbreviation { get; set; }

        /// <summary>
        /// The ID of the community the nation belongs to
        /// </summary>
        [Required]
        [DisplayName("Community")]
        public int CommunityId { get; set; }

        /// <summary>
        /// Name of the community the nation belongs to. Used in list view on index page.
        /// </summary>
        [DisplayName("Community")]
        public IEnumerable<string> CommunityNames { get; set; }

        /// <summary>
        /// List of communities for drop-downs. This is not stored in the actual model.
        /// </summary>
        public SelectList Communities { get; set; }

        /// <summary>
        /// Status of the Archive entry for the Nation in the database.
        /// </summary>
        public bool IsArchived { get; set; }
    }
}
