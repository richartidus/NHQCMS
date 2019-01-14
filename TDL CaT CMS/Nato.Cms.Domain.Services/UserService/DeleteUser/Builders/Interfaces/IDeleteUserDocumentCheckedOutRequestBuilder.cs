using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentCheckedOutRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the request for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the request for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentCheckedOutRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the request object.
        /// </summary>
        /// <returns>A built request object.</returns>
        DeleteUserDocumentCheckedOutRequest Build();
    }
}
