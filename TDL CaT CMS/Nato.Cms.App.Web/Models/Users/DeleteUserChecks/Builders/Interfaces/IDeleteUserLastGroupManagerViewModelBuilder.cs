using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserLastGroupManagerViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user"> The <see cref="User"/> to build the <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastGroupManagerViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserLastGroupManagerRequest"/> to build the <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserLastGroupManagerRequest"/> to initialize the <see cref="DeleteUserLastGroupManagerViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserLastGroupManagerViewModelBuilder SetDomainModel(
            DeleteUserLastGroupManagerRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserLastGroupManagerViewModel"/>.</returns>
        DeleteUserLastGroupManagerViewModel Build();
    }
}