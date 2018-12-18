using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using System.Linq;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface service for interacting with <see cref="Account"/> entities.
    /// </summary>
    public interface IAccountService : IBaseDbEntityService<Account>
    {
        /// <summary>
        /// Method for deleting all the <see cref="Account"/>s of the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to delete all the <see cref="Account"/>s for.</param>
        void DeleteAll(User user);

        /// <summary>
        /// Deletes an <see cref="Account"/> from the repository.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete.</param>
        void Delete(Account account);

        /// <summary>
        /// Delete an account, specifying a new <see cref="AccountRole.HeadOfDelegation"/> for the participating entity.
        /// </summary>
        /// <param name="accountToDelete">Account that is being deleted.</param>
        /// <param name="userAccount">The new account to convert into a <see cref="AccountRole.HeadOfDelegation"/>.</param>
        void DeleteWithNewHod(Account accountToDelete, Account userAccount);

        /// <summary>
        /// Returns a boolean value as to whether an account is the last active Head of Delegation
        /// for a Participating Entity.
        /// </summary>
        /// <param name="account">
        /// Account to determine whether is the last active Head of Delegation for the <see cref="Account"/>'s
        /// Participating Entity.
        /// </param>
        /// <returns>
        /// Boolean value as to whether the provided <see cref="Account"/> is the last active Head of Delegation.
        /// </returns>
        bool IsLastHodOfParticipatingEntity(Account account);

        /// <summary>
        /// Method for returning all accounts where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <returns>All groups where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.</returns>
        IQueryable<Group> GetGroupsWithLastInRoleForUser(User user, AccountRole role);
    }
}
