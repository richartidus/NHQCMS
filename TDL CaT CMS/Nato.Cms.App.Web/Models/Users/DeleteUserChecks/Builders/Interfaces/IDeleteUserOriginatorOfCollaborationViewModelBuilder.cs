using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserOriginatorOfCollaborationViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserOriginatorOfCollaborationViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> to build the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> with.
        /// </summary>
        /// <param name="deleteUserOriginatorOfCollaborationRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        IDeleteUserOriginatorOfCollaborationViewModelBuilder SetDomainModel(
            DeleteUserOriginatorOfCollaborationRequest deleteUserOriginatorOfCollaborationRequest);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.</returns>
        DeleteUserOriginatorOfCollaborationViewModel Build();
    }
}