using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for assigning a new <see cref="User"/> based on the context.
    /// </summary>
    public class AssignNewUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewUserViewModel"/> class.
        /// </summary>
        public AssignNewUserViewModel()
        {
        }

        /// <summary>
        /// Gets or sets an Id based on the context assigning a new user.
        /// </summary>
        public int ContextId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> to delete.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the new <see cref="User"/>.
        /// </summary>
        [Required]
        public int? NewUserId { get; set; }

        /// <summary>
        /// Gets or sets the the context of what the new <see cref="User"/> is being assigned to.
        /// </summary>
        [Required]
        public AssignNewUserContext? Context { get; set; }

        /// <summary>
        /// Gets or sets a select of new <see cref="User"/>s to be selected.
        /// </summary>
        public SelectList NewUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there are eligible <see cref="User"/>(s) to assign.
        /// </summary>
        public bool HasEligibleUsers { get; set; }
    }
}