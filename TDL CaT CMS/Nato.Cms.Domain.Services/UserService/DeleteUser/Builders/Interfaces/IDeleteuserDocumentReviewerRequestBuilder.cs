using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentReviewerRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentReviewerRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.
        /// </summary>
        /// <param name="user"><see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentReviewerRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentReviewerRequest"/> object.
        /// </summary>
        /// <returns>Built <see cref="DeleteUserDocumentReviewerRequest"/> object.</returns>
        DeleteUserDocumentReviewerRequest Build();
    }
}
