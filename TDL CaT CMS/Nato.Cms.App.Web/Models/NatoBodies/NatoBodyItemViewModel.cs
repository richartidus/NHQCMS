using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.NatoBodies
{
    /// <summary>
    /// View model for the NATO body views.
    /// </summary>
    public class NatoBodyItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyItemViewModel"/> class.
        /// </summary>
        /// <param name="natoBody">The Nato Body to construct the view model from.</param>
        public NatoBodyItemViewModel(NatoBody natoBody)
        {
            Id = natoBody.Id;
            Name = natoBody.Name;
            Abbreviation = natoBody.Abbreviation;
            CanArchive = natoBody.CanArchive();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyItemViewModel"/> class.
        /// </summary>
        public NatoBodyItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets a value indicating whether a <see cref="NatoBody"/> can be archived.
        /// </summary>
        public bool CanArchive { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the Nato Body
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the Nato Body
        /// </summary>
        [Required]
        [RegularExpression(
            NatoBody.NameCharactersRegex,
            ErrorMessage = "NATO body name can only contain characters from the Latin alphabet and spaces")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the NATO body
        /// </summary>
        [Required]
        [StringLength(NatoBody.AbbreviationLength)]
        [RegularExpression(
            NatoBody.AbbreviationCharactersRegex,
            ErrorMessage = "Abbreviation can only contain upper characters from the Latin alphabet")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Return the view model as a <see cref="NatoBody"/> domain model.
        /// </summary>
        /// <returns><see cref="NatoBody"/> domain model, constrcuted from the view model.</returns>
        public NatoBody ToDomainModel()
        {
            return new NatoBody(Name, Id)
            {
                Abbreviation = Abbreviation
            };
        }

        /// <summary>
        /// Return the view model as a <see cref="NatoBody"/> domain model, using an existing <see cref="NatoBody"/>.
        /// </summary>
        /// <param name="existingNatoBody">The existing <see cref="NatoBody"/> to use.</param>
        /// <returns><see cref="NatoBody"/> domain model, constrcuted from the view model and the existing <see cref="NatoBody"/>.</returns>
        public NatoBody ToUpdatedDomainModel(NatoBody existingNatoBody)
        {
            existingNatoBody.Name = Name;
            existingNatoBody.Abbreviation = Abbreviation;

            return existingNatoBody;
        }
    }
}
