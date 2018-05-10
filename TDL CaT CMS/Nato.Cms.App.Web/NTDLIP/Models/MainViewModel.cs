using System.Collections.Generic;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for main view.
    /// </summary>
    public class MainViewModel
    {
        /// <summary>
        /// Gets or sets the model for the searching of NTDLIP Data.
        /// </summary>
        public SearchBarViewModel SearchModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can manage NTDLIP <see cref="Platform"/>s.
        /// </summary>
        public bool CanManagePlatforms { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Manage <see cref="DataLink"/>s button should be shown.
        /// </summary>
        public bool CanManageDataLinks { get; set; }

        /// <summary>
        /// Gets or sets the model for the <see cref="Platform"/> data.
        /// </summary>
        public List<PlatformDisplayTableViewModel> TableModels { get; set; }
    }
}
