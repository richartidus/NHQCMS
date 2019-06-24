using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces
{
    /// <summary>
    /// Interface for <see cref="BaseDeleteUserValidator"/>.
    /// </summary>
    public interface IDeleteUserValidator
    {
        /// <summary>
        /// Gets a value indicating whether the current user is valid to be deleted.
        /// </summary>
        /// <param name="user">The user to validate.</param>
        /// <returns>True if the user is valid to be deleted.</returns>
        bool CanBeDeleted(User user);
    }
}
