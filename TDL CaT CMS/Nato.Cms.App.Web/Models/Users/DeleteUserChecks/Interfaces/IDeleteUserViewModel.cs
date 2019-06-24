using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces
{
    /// <summary>
    /// Interface for delete user view models
    /// </summary>
    public interface IDeleteUserViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        [Required]
        int? UserId { get; set; }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        int ActionsRequired { get; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        bool CanBeDeleted { get; }

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/>.
        /// </summary>
        DeleteUserRequestType RequestType { get; }
    }
}