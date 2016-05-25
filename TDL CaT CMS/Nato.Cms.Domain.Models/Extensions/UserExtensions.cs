using Nato.Cms.Domain.Services.UserService.Exceptions;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Extension methods for the <see cref="User"/> class.
    /// </summary>
    public static class UserExtensions
    {
        /// <summary>
        /// Gets the users role within the passed group.
        /// </summary>
        /// <param name="user">User to retrieve role within group for.</param>
        /// <param name="group">The group to get the role from.</param>
        /// <returns>Users role in group. Throws <see cref="GroupAccountNotFoundException"/> if the user is not in the group.</returns>
        public static Role GetRoleInGroup(this User user, Group group)
        {
            var groupAccount = user.Accounts.FirstOrDefault(account =>
                account.Group.Id == group.Id
                && account.Status == Account.AccountStatus.Activated);

            if (groupAccount == null)
            {
                throw new GroupAccountNotFoundException($"Unable to get users role in group {group.Name}; account does not exist.");
            }

            return groupAccount.Role;
        }

        /// <summary>
        /// Gets a enumerable of groups where the user has an active account and the passed role.
        /// </summary>
        /// <param name="user">The user to retrieve groups with role for.</param>
        /// <param name="role">The role to find.</param>
        /// <returns>Enumerable of groups where this user has the passed role.</returns>
        public static IEnumerable<Group> GetGroupsWithRole(this User user, Role role)
        {
            var groupResults = user.Accounts.Where(
                account =>
                    account.Role == role
                    && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.Group);

            return groupResults;
        }

        /// <summary>
        /// Gets all groups the user has an activated account in.
        /// </summary>
        /// <param name="user">The user to retrieve active groups for.</param>
        /// <returns>IEnumerable of Groups which the user belongs to and has an activated account.</returns>
        public static IEnumerable<Group> GetActiveGroups(this User user)
        {
            var userActivatedAccounts = user.Accounts
                .Where(account => account.Status == Account.AccountStatus.Activated);

            var activeGroups = userActivatedAccounts.Select(account => account.Group);

            return activeGroups;
        }

        /// <summary>
        /// Gets a enumerable of accounts where the user has the passed status.
        /// </summary>
        /// <param name="user">The user to get accounts for.</param>
        /// <param name="status">The status to find.</param>
        /// <returns>Enumerable of accounts where this user has the passed status.</returns>
        public static IEnumerable<Account> GetAccountsWithStatus(this User user, Account.AccountStatus status)
        {
            return user.Accounts.Where(account =>
                account.Status == status);
        }
    }
}
