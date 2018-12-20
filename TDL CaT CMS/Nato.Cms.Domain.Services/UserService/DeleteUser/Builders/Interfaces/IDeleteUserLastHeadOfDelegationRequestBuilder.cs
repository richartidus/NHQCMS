using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserLastHeadOfDelegationRequestBuilder"/>
    /// </summary>
    public interface IDeleteUserLastHeadOfDelegationRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastHeadOfDelegationRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastHeadOfDelegationRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</returns>
        DeleteUserLastHeadOfDelegationRequest Build();
    }
}
