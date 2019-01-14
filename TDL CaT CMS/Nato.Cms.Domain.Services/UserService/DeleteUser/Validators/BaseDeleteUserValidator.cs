using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Base class for all check validators.
    /// </summary>
    public abstract class BaseDeleteUserValidator : IDeleteUserValidator
    {
        /// <summary>
        /// Gets a value indicating whether the current user is valid to be deleted.
        /// </summary>
        /// <param name="user">The user to validate.</param>
        /// <returns>True if the user is valid to be deleted.</returns>
        public abstract bool CanBeDeleted(User user);
    }
}
