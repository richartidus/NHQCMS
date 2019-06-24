using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserViewModelBuilderFactory"/>.
    /// </summary>
    public interface IDeleteUserViewModelBuilderFactory
    {
        /// <summary>
        /// Method for getting the <see cref="IDeleteUserViewModel"/> for the given <see cref="IDeleteUserRequest"/>.
        /// </summary>
        /// <param name="request">The <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> for.</param>
        /// <returns>A <see cref="IDeleteUserViewModel"/> for the given <see cref="IDeleteUserRequest"/>.</returns>
        IDeleteUserViewModel GetViewModel(IDeleteUserRequest request);
    }
}