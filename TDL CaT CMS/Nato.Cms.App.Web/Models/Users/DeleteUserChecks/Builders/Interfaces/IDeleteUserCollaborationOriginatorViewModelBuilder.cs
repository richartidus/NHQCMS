using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserCollaborationOriginatorViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserCollaborationOriginatorViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserCollaborationOriginatorRequest"/> to build the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserCollaborationOriginatorRequest"/> to initialize the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserCollaborationOriginatorViewModelBuilder SetDomainModel(
            DeleteUserCollaborationOriginatorRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCollaborationOriginatorViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserCollaborationOriginatorViewModel"/>.</returns>
        DeleteUserCollaborationOriginatorViewModel Build();
    }
}