using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.</param>
        /// <returns>This builder.</returns>
        DeleteUserRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserRequest"/> object.
        /// </summary>
        /// <returns>The <see cref="DeleteUserRequest"/> object.</returns>
        DeleteUserRequest Build();
    }
}
