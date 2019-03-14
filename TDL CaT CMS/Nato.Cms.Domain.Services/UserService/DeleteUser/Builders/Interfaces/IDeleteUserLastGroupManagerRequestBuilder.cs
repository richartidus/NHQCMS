using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserLastGroupManagerRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserLastGroupManagerRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/>.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastGroupManagerRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserHeadOfBranchRequest"/>.</returns>
        DeleteUserLastGroupManagerRequest Build();
    }
}
