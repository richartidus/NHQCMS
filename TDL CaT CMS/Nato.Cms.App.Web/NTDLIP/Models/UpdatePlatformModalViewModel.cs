using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// View model for the update <see cref="Platform"/> modal.
    /// </summary>
    public class UpdatePlatformModalViewModel
    {
        /// <summary>
        /// Gets or sets the database Id of the <see cref="Platform"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Nation responsible for the <see cref="Platform"/>.
        /// </summary>
        [Required]
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the name for the <see cref="Platform"/>.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the selected Id for <see cref="AvailableServices"/>.
        /// </summary>
        [Required]
        [DisplayName("Service")]
        public int? ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the available <see cref="Service"/> for the <see cref="Platform"/>.
        /// </summary>
        public SelectList AvailableServices { get; set; } = new SelectList(new List<string> { "1", "2" });

        /// <summary>
        /// Gets or sets the version of the <see cref="Platform"/>.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the selected Id for <see cref="PlatformRole"/>.
        /// </summary>
        [DisplayName("Role")]
        public int? RoleId { get; set; }

        /// <summary>
        /// Gets or sets the available role of the <see cref="Platform"/>.
        /// </summary>
        public SelectList AvailableRoles { get; set; } = new SelectList(new List<string> { "1", "2" });

        /// <summary>
        /// Gets or sets the comment of the <see cref="Platform"/>.
        /// </summary>
        [DisplayName("Comments")]
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the retirement year of the <see cref="Platform"/>.
        /// </summary>
        [Required]
        [DisplayName("Retirement Year")]
        [Range(1900, 9999, ErrorMessage = "Retirement Year must be between 1900 and 9999")]
        public int? RetirementYear { get; set; }

        /// <summary>
        /// Gets or sets the release date of the <see cref="Platform"/>.
        /// </summary>
        [Required]
        [DisplayName("Release Date")]
        [Range(1900, 9999, ErrorMessage = "Source Release must be between 1900 and 9999")]
        public int? ReleaseDate { get; set; }
    }
}