using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for the list on the Join group page.
    /// Adds extra properties to the Group view model.
    /// </summary>
    public class JoinGroupListViewModel : GroupViewModel
    {
        /// <summary>
        /// Gets or sets the users status in the group. Null for no account in group.
        /// </summary>
        public AccountStatus? UserStatusInGroup { get; set; }
    }
}
