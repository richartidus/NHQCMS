using System.ComponentModel;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// Represents an instance of <see cref="PlatformDisplayTableViewModel"/>.
    /// </summary>
    public class PlatformDisplayTableViewModel
    {
        /// <summary>
        /// Gets or sets the <see cref="Platform"/>Id.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the Nation.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Service"/>.
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Platform"/>.
        /// </summary>
        public string Platform { get; set; }

        /// <summary>
        /// Gets or sets the Version.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PlatformRole"/>.
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Gets or sets the RetirementYear.
        /// </summary>
        [DisplayName("Retirement Year")]
        public string RetirementYear { get; set; }

        /// <summary>
        /// Gets or sets the value indicating whether the user is able to modify a <see cref="Platform"/>.
        /// </summary>
        public int CanEdit { get; set; }
    }
}
