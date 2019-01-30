using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="IDeleteUserLastHeadOfDelegationViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserLastHeadOfDelegationViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user"> The <see cref="User"/> to build the <see cref="IDeleteUserLastHeadOfDelegationViewModelBuilder"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastHeadOfDelegationViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserLastHeadOfDelegationRequest"/> to initialize the <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserLastHeadOfDelegationRequest"/> to initialize the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastHeadOfDelegationViewModelBuilder SetDomainModel(
            DeleteUserLastHeadOfDelegationRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserLastGroupManagerViewModel"/>.</returns>
        DeleteUserLastHeadOfDelegationViewModel Build();
    }
}