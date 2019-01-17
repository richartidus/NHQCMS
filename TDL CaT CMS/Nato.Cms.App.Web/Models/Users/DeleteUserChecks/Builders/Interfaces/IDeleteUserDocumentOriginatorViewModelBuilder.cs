using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentOriginatorViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentOriginatorViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentOriginatorRequest"/> to build the view <see cref="DeleteUserDocumentOriginatorViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserDocumentOriginatorRequest"/> to intialize the <see cref="DeleteUserDocumentOriginatorViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentOriginatorViewModelBuilder SetDomainModel(
            DeleteUserDocumentOriginatorRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserDocumentOriginatorViewModel"/>.</returns>
        DeleteUserDocumentOriginatorViewModel Build();
    }
}