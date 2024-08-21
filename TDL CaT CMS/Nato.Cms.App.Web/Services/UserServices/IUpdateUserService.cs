using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Services.UserServices.Implementations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Services.UserServices
{
    /// <summary>
    /// Interface for the <see cref="UpdateUserService"/>.
    /// </summary>
    public interface IUpdateUserService
    {
        /// <summary>
        /// Where required, modifies the list of checked out documents for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="currentUser">The logged in <see cref="User"/> performing the update</param>
        /// <param name="viewModel">The request payload as a <see cref="UserDetailsViewModel"/></param>
        /// <returns>An updated <see cref="User"/></returns>
        User UpdateUser(User currentUser, UserDetailsViewModel viewModel);

        /// <summary>
        /// Gets the updated user details.
        /// </summary>
        /// <param name="currentUser">The logged in <see cref="User"/> performing the update</param>
        /// <param name="userDetailsViewModel">The request payload as a <see cref="UserDetailsViewModel"/></param>
        /// <returns>A <see cref="UpdateUserConfirmationViewModel"/></returns>
        UpdateUserConfirmationViewModel GetUpdatedUserDetails(User currentUser, UserDetailsViewModel userDetailsViewModel);
    }
}
