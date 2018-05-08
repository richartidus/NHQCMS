using System.ComponentModel;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// Represents an instance of PlatformDisplayTableViewModel.
    /// </summary>
    public class PlatformDisplayTableViewModel
    {
        /// <summary>
        /// Gets or sets the PlatformID.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the Nation.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the Service.
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// Gets or sets the Platform.
        /// </summary>
        public string Platform { get; set; }

        /// <summary>
        /// Gets or sets the Vesion.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the Role.
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Gets or sets the RetirementYear.
        /// </summary>
        [DisplayName("Retirement Year")]
        public string RetirementYear { get; set; }

        /// <summary>
        /// Gets or sets the value indicating whether the user is able to modify a platform.
        /// </summary>
        public int CanEdit { get; set; }
    }
}
