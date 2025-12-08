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
        /// Deletes an <see cref="Account"/>, except in the event that the account holder is the last <see cref="AccountRole.HeadOfDelegation"/>, without specifying a new <see cref="AccountRole.HeadOfDelegation"/> and without notifications for the <see cref="User"/>s of the participating entity.
        /// </summary>
        /// <param name="accountToDelete">Account that is being deleted.</param>
        void SafeSilentDelete(Account accountToDelete);

        /// <summary>
        /// Assign a new <see cref="AccountRole.HeadOfDelegation"/> for the participating entity.
        /// </summary>
        /// <param name="actioningHodAccountId">The identifier for the <see cref="Account"/> actioning this operation.</param>
        /// <param name="nominatedHodAccountId">The identifier for the <see cref="Account"/> being assigned <see cref="AccountRole.HeadOfDelegation"/>.</param>
        void AssignHod(int actioningHodAccountId, int nominatedHodAccountId);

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

        /// <summary>
        /// Method for returning all accounts where a <see cref="User"/> of a nation is last in specified <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <returns>All groups where a <see cref="User"/> is last in specified <see cref="AccountRole"/>.</returns>
        IQueryable<Group> GetGroupsWithLastInRoleForNationalUser(User user, AccountRole role);

        /// <summary>
        /// Method for checking if given <see cref="User"/> has <see cref="Account"/> that is the last one in a given
        /// <see cref="AccountRole"/> for a given <see cref="Group"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <param name="role"><see cref="AccountRole"/> to check.</param>
        /// <param name="group"><see cref="Group"/> to check.</param>
        /// <returns>Boolean value as whether given <see cref="User"/> has <see cref="Account"/> that is the last one in a given
        /// <see cref="AccountRole"/> for a given <see cref="Group"/>.</returns>
        bool IsUserLastInRoleForGivenGroup(User user, AccountRole role, Group group);
    }
}
