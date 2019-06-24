using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces
{
    /// <summary>
    /// Interface for delete user validators.
    /// </summary>
    public interface IDeleteUserRequestValidator
    {
        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is valid to delete.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to validate.</param>
        /// <returns>True if the user passed validation to be deleted.</returns>
        bool CanUserBeDeleted(User user);
    }
}
