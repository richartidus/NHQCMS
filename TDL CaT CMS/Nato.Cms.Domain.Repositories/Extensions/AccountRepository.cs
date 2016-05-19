using System.Linq;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Exceptions;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the AccountRepository.
    /// </summary>
    public static class AccountRepository
    {
        /// <summary>
        /// Gets an account for a user within a group.
        /// </summary>
        /// <param name="accountRepository">Repository being extended.</param>
        /// <param name="user">The user to get the account of.</param>
        /// <param name="group">The group to the account is for.</param>
        /// <returns>True if permission is assigned to account, false otherwise.</returns>
        public static Account Get(
            this GenericRepository<Account> accountRepository,
            User user,
            Group group)
        {
            var groupAccount = accountRepository
                .Get(
                    account =>
                        account.User.Id == user.Id &&
                        account.Group.Id == group.Id)
                .FirstOrDefault();

            if (groupAccount == null)
            {
                throw new EntityNotFoundException(
                    string.Format(
                        "Account for User ID: {0} | Group ID: {1} could not be found.",
                        user.Id,
                        group.Id));
            }

            return groupAccount;
        }
    }
}
