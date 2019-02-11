using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.MultinationalOrganisations
{
    /// <summary>
    /// View model for the <see cref="MultinationalOrganisation"/> views.
    /// </summary>
    public class MultinationalOrganisationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationItemViewModel"/> class.
        /// </summary>
        /// <param name="multinationalOrganisation">The <see cref="MultinationalOrganisation"/> to construct the view model from.</param>
        public MultinationalOrganisationItemViewModel(MultinationalOrganisation multinationalOrganisation)
        {
            Id = multinationalOrganisation.Id;
            Name = multinationalOrganisation.Name;
            Abbreviation = multinationalOrganisation.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationItemViewModel"/> class.
        /// </summary>
        public MultinationalOrganisationItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database Id of the <see cref="MultinationalOrganisation"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="MultinationalOrganisation"/>.
        /// </summary>
        [Required]
        [RegularExpression(
            MultinationalOrganisation.NameCharactersRegex,
            ErrorMessage = "Name can only contain characters from the Latin alphabet and spaces")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the <see cref="MultinationalOrganisation"/>.
        /// </summary>
        [Required]
        [StringLength(MultinationalOrganisation.AbbreviationLength)]
        [RegularExpression(
            MultinationalOrganisation.AbbreviationCharactersRegex,
            ErrorMessage = "Abbreviation can only contain upper characters from the Latin alphabet")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Return the view model as a <see cref="MultinationalOrganisation"/> domain model.
        /// </summary>
        /// <returns><see cref="MultinationalOrganisation"/> domain model, constrcuted from the view model.</returns>
        public MultinationalOrganisation ToDomainModel()
        {
            return new MultinationalOrganisation(Name, Abbreviation, Id);
        }

        /// <summary>
        /// Return the view model as a <see cref="MultinationalOrganisation"/> domain model, using an existing <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="existingMultinationalOrganisation">The existing <see cref="MultinationalOrganisation"/> to use.</param>
        /// <returns><see cref="MultinationalOrganisation"/> domain model, constrcuted from the view model and the existing <see cref="MultinationalOrganisation"/>.</returns>
        public MultinationalOrganisation ToUpdatedDomainModel(MultinationalOrganisation existingMultinationalOrganisation)
        {
            existingMultinationalOrganisation.Name = Name;
            existingMultinationalOrganisation.Abbreviation = Abbreviation;

            return existingMultinationalOrganisation;
        }
    }
}
