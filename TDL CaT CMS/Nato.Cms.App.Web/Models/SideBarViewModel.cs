using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model containing information required to render the side bar
    /// </summary>
    public class SideBarViewModel
    {
        /// <summary>
        /// The id of the group the user is currently viewing
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// Name of the group being viewed
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Logo of the group
        /// </summary>
        public string GroupLogo { get; set; }

        /// <summary>
        /// Role of the user within the group
        /// </summary>
        public AccountRole? GroupUserRole { get; set; }

        /// <summary>
        /// Whether the user can cast votes
        /// </summary>
        public bool CanCastVotes { get; set; }

        /// <summary>
        /// If the NTDLIP link should be displayed
        /// </summary>
        public bool NtdlipActive { get; set; }
    }
}
