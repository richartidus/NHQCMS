using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Editors.ActioneeList
{
    /// <summary>
    /// View model for editing actionees (<see cref="DocumentOwner"/>) associated with an <see cref="BaseActionItem"/>.
    /// </summary>
    public class ActioneeViewModel
    {
        /// <summary>
        /// Gets or sets the list of actionees to be included.
        /// </summary>
        [Required]
        [DisplayName("Included")]
        public ActioneeListViewModel ExplicitlyIncludedActionees { get; set; }
            = new ActioneeListViewModel();

        /// <summary>
        /// Gets or sets the list of actionees that have self-exempted.
        /// </summary>
        [Required]
        [DisplayName("Self Exempted")]
        public ActioneeListViewModel SelfExemptedActionees { get; set; }
            = new ActioneeListViewModel();
    }
}
