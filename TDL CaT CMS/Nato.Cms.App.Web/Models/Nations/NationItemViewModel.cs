using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Nations
{
    /// <summary>
    /// Represents a simplified model of the Nation domain object for use between controller and view
    /// </summary>
    public class NationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NationItemViewModel"/> class.
        /// </summary>
        public NationItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database Id of the Nation
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the Nation
        /// </summary>
        [Required]
        [RegularExpression(
            NatoBody.NameCharactersRegex,
            ErrorMessage = "Nation name can only contain characters from the Latin alphabet and spaces")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the nation
        /// </summary>
        [Required]
        [StringLength(
            Nation.AbbreviationLength,
            ErrorMessage = "Invalid Abbreviation length",
            MinimumLength = Nation.AbbreviationLength)]
        [RegularExpression(
            Nation.AbbreviationCharactersRegex,
            ErrorMessage = "Abbreviation can only contain upper characters from the Latin alphabet")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the short Abbreviation of the nation
        /// </summary>
        [Required]
        [DisplayName("Short Abbreviation")]
        [StringLength(
            Nation.ShortAbbreviationLength,
            ErrorMessage = "Invalid short abbreviation length",
            MinimumLength = Nation.ShortAbbreviationLength)]
        [RegularExpression(
            Nation.AbbreviationCharactersRegex,
            ErrorMessage = "Short abbreviation can only contain upper characters from the Latin alphabet")]
        public string ShortAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Community"/> entities that the <see cref="Nation"/> is part of.
        /// </summary>
        public IEnumerable<CheckableListTableViewModel> Communities { get; set; }

        /// <summary>
        /// Gets or sets the name of the community the nation belongs to. Used in list view on index page.
        /// </summary>
        [DisplayName("Communities")]
        public IEnumerable<string> CommunityNames { get; set; }

        /// <summary>
        /// Gets or sets the name of the originators choice the nation belongs to. Used in list view on index page.
        /// </summary>
        [DisplayName("Originators Choices")]
        public IEnumerable<string> OriginatorsChoicesNames { get; set; }

        /// <summary>
        /// Gets or sets the names of all the releasabilities for this nation.
        /// </summary>
        [DisplayName("Releasabilities")]
        public IEnumerable<string> ReleasabilityNames { get; set; }
    }
}
