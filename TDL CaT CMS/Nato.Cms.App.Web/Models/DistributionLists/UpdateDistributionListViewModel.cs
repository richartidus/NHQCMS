using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model for updating an existing <see cref="DistributionList"/>.
    /// </summary>
    public class UpdateDistributionListViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the list being updated.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the list.
        /// </summary>
        [Required]
        [MaxLength(DistributionList.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the people to include on the list.
        /// </summary>
        [DisplayName("Included Users")]
        public PeoplePickerViewModel IncludedUsers { get; set; }
            = new PeoplePickerViewModel();
    }
}