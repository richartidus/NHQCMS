using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Communities
{
    /// <summary>
    /// View model used in views related to the Community model
    /// </summary>
    public class CommunityItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityItemViewModel"/> class.
        /// </summary>
        /// <param name="community">Community to construct view model with.</param>
        public CommunityItemViewModel(Community community)
        {
            Id = community.Id;
            Name = community.Name;
            Abbreviation = community.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityItemViewModel"/> class.
        /// </summary>
        public CommunityItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the unique ID of the community
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the community
        /// </summary>
        [Required]
        [MaxLength(60)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the community.
        /// </summary>
        [Required]
        [MaxLength(Community.ABBREVIATION_MAX_LENGTH, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Convert the view model to a <see cref="Community"/>.
        /// </summary>
        /// <returns>A <see cref="Community"/>, derived from the view model.</returns>
        public Community ToDomainModel()
        {
            return new Community(Name, Abbreviation, Id);
        }

        /// <summary>
        /// Convert the view model to a <see cref="Community"/>, updating an existing domain model.
        /// </summary>
        /// <param name="community">Domain model to update.</param>
        public void UpdateDomainModel(Community community)
        {
            community.Name = Name;
            community.Abbreviation = Abbreviation;
        }
    }
}
