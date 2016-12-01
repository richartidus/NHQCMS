using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Represents a single <see cref="AdditionalRole"/>.
    /// </summary>
    public class AdditionalRoleUserViewModel
    {
        /// <summary>
        /// Gets or sets the <see cref="User"/> Id that the user has selected.
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="User"/> that is currently selected.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AdditionalRole"/> that the user has selected.
        /// </summary>
        public AdditionalRole Role { get; set; }
    }
}