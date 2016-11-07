using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model for creating a new <see cref="DistributionList"/>.
    /// </summary>
    public class NewDistributionListViewModel
    {
        /// <summary>
        /// Gets or sets the name for the new list.
        /// </summary>
        [Required]
        [MaxLength(DistributionList.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the people to include on the new list.
        /// </summary>
        [DisplayName("Included Users")]
        public PeoplePickerViewModel IncludedUsers { get; set; }
            = new PeoplePickerViewModel();
    }
}