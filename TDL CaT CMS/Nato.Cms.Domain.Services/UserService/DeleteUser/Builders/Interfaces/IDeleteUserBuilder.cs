using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for delete user builders.
    /// </summary>
    public interface IDeleteUserBuilder
    {
        /// <summary>
        /// Gets the type of the builder.
        /// </summary>
        DeleteUserRequestType Type { get; }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IDeleteUserBuilder SetUser(User user);

        /// <summary>
        /// Method for building and returning the <see cref="IDeleteUserRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="IDeleteUserRequest"/>.</returns>
        IDeleteUserRequest Build();
    }
}
