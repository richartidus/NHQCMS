using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserCollaborationOriginatorRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserCollaborationOriginatorRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorRequest"/>.</param>
        /// <returns>This builder.</returns>
        IDeleteUserCollaborationOriginatorRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserCollaborationOriginatorRequest"/>.</returns>
        DeleteUserCollaborationOriginatorRequest Build();
    }
}
