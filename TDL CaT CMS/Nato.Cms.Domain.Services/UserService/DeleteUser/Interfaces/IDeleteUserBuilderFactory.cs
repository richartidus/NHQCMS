using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserBuilderFactory"/>.
    /// </summary>
    public interface IDeleteUserBuilderFactory
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="userBeingDeleted">The <see cref="User"/> being deleted.</param>
        /// <returns>This <see cref="IDeleteUserBuilderFactory"/>.</returns>
        IDeleteUserBuilderFactory SetUser(User userBeingDeleted);

        /// <summary>
        /// Method for getting and returning the <see cref="IDeleteUserRequest"/> for the given <see cref="DeleteUserRequestType"/>.
        /// </summary>
        /// <param name="type">The type of <see cref="IDeleteUserRequest"/> to return.</param>
        /// <returns>A <see cref="IDeleteUserRequest"/>.</returns>
        IDeleteUserRequest GetDeleteUserRequest(DeleteUserRequestType type);
    }
}
