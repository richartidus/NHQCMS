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
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentCheckedOutRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutRequest"/>.</returns>
        DeleteUserDocumentCheckedOutRequest Build();
    }
}
