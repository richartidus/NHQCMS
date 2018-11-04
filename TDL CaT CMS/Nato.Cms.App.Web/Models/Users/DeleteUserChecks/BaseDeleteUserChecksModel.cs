using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// Base class for all delete <see cref="User"/> check models.
    /// </summary>
    public abstract class BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public abstract int ActionsRequired { get; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public abstract bool RequiresAction { get; }
    }
}