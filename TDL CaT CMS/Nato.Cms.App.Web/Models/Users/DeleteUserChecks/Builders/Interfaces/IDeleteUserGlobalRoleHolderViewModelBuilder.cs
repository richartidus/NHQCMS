using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserGlobalRoleHolderViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleHolderViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserGlobalRoleHolderViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserGlobalRoleRequest"/> to initialize the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserGlobalRoleRequest"/> to intialize the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <returns>This builder.</returns>
        IDeleteUserGlobalRoleHolderViewModelBuilder SetDomainModel(DeleteUserGlobalRoleRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</returns>
        DeleteUserGlobalRoleHolderViewModel Build();
    }
}