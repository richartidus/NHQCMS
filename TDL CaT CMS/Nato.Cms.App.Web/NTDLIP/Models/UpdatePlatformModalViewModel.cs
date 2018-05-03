using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// View model for the update platform modal.
    /// </summary>
    public class UpdatePlatformModalViewModel
    {
        /// <summary>
        /// Gets or sets the database Id of the <see cref="Platform"/> being edited.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Nation responsible for the <see cref="Platform"/>.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the name for the <see cref="Platform"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the selected Id for <see cref="AvailableServices"/>.
        /// </summary>
        public int? ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the available services for the <see cref="Platform"/>.
        /// </summary>
        public SelectList AvailableServices { get; set; } = new SelectList(new List<string> { "1", "2" });

        /// <summary>
        /// Gets or sets the version of the <see cref="Platform"/>.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the selected id for <see cref="AvailableRoles"/>.
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// Gets or sets the available role of the <see cref="Platform"/>.
        /// </summary>
        public SelectList AvailableRoles { get; set; } = new SelectList(new List<string> { "1", "2" });

        /// <summary>
        /// Gets or sets the comment of the <see cref="Platform"/>.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the retirement year of the <see cref="Platform"/>.
        /// </summary>
        public int? RetirementYear { get; set; }

        /// <summary>
        /// Gets or sets the release date of the <see cref="Platform"/>.
        /// </summary>
        public int? ReleaseDate { get; set; }
    }
}