using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the delete user view model builders.
    /// </summary>
    public interface IDeleteUserViewModelBuilder
    {
        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModelBuilder"/>.
        /// </summary>
        DeleteUserRequestType BuilderType { get; }

        /// <summary>
        /// Method for setting the <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> with.</param>
        /// <returns>This <see cref="IDeleteUserViewModelBuilder"/>.</returns>
        IDeleteUserViewModelBuilder SetDomainModel(IDeleteUserRequest domainModel);

        /// <summary>
        /// Method for building and returning the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="IDeleteUserViewModel"/>.</returns>
        IDeleteUserViewModel Build();
    }
}