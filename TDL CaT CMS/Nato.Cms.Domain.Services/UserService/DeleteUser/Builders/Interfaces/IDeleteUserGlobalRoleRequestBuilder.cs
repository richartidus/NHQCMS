using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserGlobalRoleRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserGlobalRoleRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserGlobalRoleRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/>.</returns>
        DeleteUserGlobalRoleRequest Build();
    }
}
