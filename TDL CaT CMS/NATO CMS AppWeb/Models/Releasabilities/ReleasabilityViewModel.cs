using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// View model for the Releasability model
    /// </summary>
    public class ReleasabilityViewModel
    {
        public ReleasabilityViewModel()
        {
            Members = new ReleasabilityMembersViewModel();
        }

        /// <summary>
        /// The ID of the Releasability.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the Releasability.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// The members that belong to the Releasability.
        /// </summary>
        public ReleasabilityMembersViewModel Members { get; set; }
    }
}
