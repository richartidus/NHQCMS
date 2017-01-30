using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model containing information required to render the side bar
    /// </summary>
    public class SideBarViewModel
    {
        /// <summary>
        /// Gets or sets the id of the group the user is currently viewing.
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets name of the group being viewed.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets logo of the group.
        /// </summary>
        public string GroupLogo { get; set; }

        /// <summary>
        /// Gets or sets role of the user within the group.
        /// </summary>
        public AccountRole? GroupUserRole { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can cast votes.
        /// </summary>
        public bool CanCastVotes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage <see cref="Account"/> requests.
        /// </summary>
        public bool CanManagePendingAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage <see cref="ConfigurationItem"/>s.
        /// </summary>
        public bool CanManageConfigurationItems { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage <see cref="Meeting"/>s.
        /// </summary>
        public bool CanManageMeetings { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage <see cref="VotingPeriod"/>s.
        /// </summary>
        public bool CanManageVotingPeriods { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage <see cref="Group"/>s.
        /// </summary>
        public bool CanManageManageGroups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage missing <see cref="File"/>s.
        /// </summary>
        public bool CanManageMissingFiles { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user has the <see cref="Permission.DocumentsUploadLegacyDocuments"/>
        /// permission.
        /// </summary>
        public bool CanUploadLegacyDocuments { get; set; }

        /// <summary>
        /// Gets a value indicating whether the user can manage something.
        /// </summary>
        public bool CanManage =>
            CanCastVotes
            || CanManagePendingAccess
            || CanManageConfigurationItems
            || CanManageMeetings
            || CanManageVotingPeriods
            || CanManageManageGroups
            || CanManageMissingFiles;

        /// <summary>
        /// Gets or sets a value indicating whether NTDLIP link should be displayed.
        /// </summary>
        public bool NtdlipActive { get; set; }
    }
}
