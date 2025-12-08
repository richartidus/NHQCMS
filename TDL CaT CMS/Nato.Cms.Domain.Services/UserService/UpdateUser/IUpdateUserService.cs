using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.UserService.UpdateUser.Implementation;

namespace Nato.Cms.Domain.Services.UserService.UpdateUser
{
    /// <summary>
    /// Interface for the <see cref="UpdateUserService"/>.
    /// </summary>
    public interface IUpdateUserService
    {
        /// <summary>
        /// Where required, modifies the list of checked out documents for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who may have documents checked out</param>
        void TryUpdateUserAccounts(User user);
    }
}
