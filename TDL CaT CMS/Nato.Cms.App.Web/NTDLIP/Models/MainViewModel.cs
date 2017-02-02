using System.Collections.Generic;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class MainViewModel
    {
        /// <summary>
        /// Model for the searching of NTDLIP Data
        /// </summary>
        public SearchBarViewModel SearchModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage NTDLIP Platforms.
        /// </summary>
        public bool CanManagePlatforms { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Manage Data Links button should be shown.
        /// </summary>
        public bool CanManageDataLinks { get; set; }

        /// <summary>
        /// Model for the Platform data
        /// </summary>
        public List<PlatformDisplayTableViewModel> TableModels { get; set; }
    }
}
