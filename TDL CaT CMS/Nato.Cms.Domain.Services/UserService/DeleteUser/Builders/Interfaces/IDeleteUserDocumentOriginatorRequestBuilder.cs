using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentOriginatorRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentOriginatorRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/>.</returns>
        DeleteUserDocumentOriginatorRequest Build();
    }
}
