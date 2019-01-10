using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserOriginatorOfCollaborationBuilder"/>.
    /// </summary>
    public interface IDeleteUserOriginatorOfCollaborationBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserOriginatorOfCollaborationRequest"/>.</param>
        /// <returns>This builder.</returns>
        IDeleteUserOriginatorOfCollaborationBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserOriginatorOfCollaborationRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserOriginatorOfCollaborationRequest"/>.</returns>
        DeleteUserOriginatorOfCollaborationRequest Build();
    }
}
