using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Editors.ActioneeList
{
    /// <summary>
    /// View model for editing actionees (<see cref="DocumentOwner"/>) associated with an <see cref="ActionItem"/>.
    /// </summary>
    public class ActioneeViewModel
    {
        /// <summary>
        /// Gets or sets the list of actionees to be included.
        /// </summary>
        [Required]
        [DisplayName("Included")]
        public ActioneeListViewModel IncludedActionees { get; set; }
            = new ActioneeListViewModel();

        /// <summary>
        /// Gets or sets the list of actionees that are exempt.
        /// </summary>
        [Required]
        [DisplayName("Exempt")]
        public ActioneeListViewModel ExemptActionees { get; set; }
            = new ActioneeListViewModel();
    }
}
