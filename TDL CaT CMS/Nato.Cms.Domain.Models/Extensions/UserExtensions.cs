using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Extension methods for the <see cref="User"/> class.
    /// </summary>
    public static class UserExtensions
    {
        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> has an active <see cref="Account"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> has an active <see cref="Account"/>.</returns>
        public static bool HasActiveAccount(this User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null");
            }

            return user.Accounts.Any(acc => acc.Status == AccountStatus.Activated);
        }

        /// <summary>
        /// Gets the users role within the passed group.
        /// </summary>
        /// <param name="user">User to retrieve role within group for.</param>
        /// <param name="group">The group to get the role from.</param>
        /// <returns>Users role in group. Throws <see cref="GroupAccountNotFoundException"/> if the user is not in the group.</returns>
        public static AccountRole GetRoleInGroup(this User user, Group group)
        {
            var groupAccount = user.Accounts.FirstOrDefault(account =>
                account.Group.Id == group.Id
                && account.Status == AccountStatus.Activated);

            if (groupAccount == null)
            {
                throw new GroupAccountNotFoundException($"Unable to get users role in group {group.Name}; account does not exist.");
            }

            return groupAccount.Role;
        }

        /// <summary>
        /// Gets the <see cref="User"/>s <see cref="AccountRole.HeadOfDelegation"/>s.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get the <see cref="AccountRole.HeadOfDelegation"/>s for.</param>
        /// <returns>The <see cref="AccountRole.HeadOfDelegation"/>s for the <see cref="User"/>.</returns>
        public static IEnumerable<Account> GetHeadOfDelegates(this User user)
        {
            return user.GetGroupsWithRole(AccountRole.User)
                .SelectMany(group => group.GetActiveHeadOfDelegations(user.GetUserOwner()))
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Returns a boolean value as to whether the provided user is a <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        /// <param name="user">User to determine whether the provided user is a <see cref="AccountRole.HeadOfDelegation"/>.</param>
        /// <param name="hodUser">The <see cref="AccountRole.HeadOfDelegation"/> to check against.</param>
        /// <returns>True or false.</returns>
        public static bool IsHodForUser(this User user, User hodUser)
        {
            return user.GetHeadOfDelegates()
                .Select(account => account.User)
                .Contains(hodUser);
        }

        /// <summary>
        /// Gets a enumerable of groups where the user has an active account and the passed role.
        /// </summary>
        /// <param name="user">The user to retrieve groups with role for.</param>
        /// <param name="role">The role to find.</param>
        /// <returns>Enumerable of groups where this user has the passed role.</returns>
        public static IEnumerable<Group> GetGroupsWithRole(this User user, AccountRole role)
        {
            var groupResults = user.Accounts.Where(
                account =>
                    account.Role == role
                    && account.Status == AccountStatus.Activated)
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
            return user.Accounts
                .Where(account => account.Status == AccountStatus.Activated && account.Group.Archived == false)
                .Select(account => account.Group);
        }

        /// <summary>
        /// Gets a enumerable of accounts where the user has the passed status.
        /// </summary>
        /// <param name="user">The user to get accounts for.</param>
        /// <param name="status">The status to find.</param>
        /// <returns>Enumerable of accounts where this user has the passed status.</returns>
        public static IEnumerable<Account> GetAccountsWithStatus(this User user, AccountStatus status)
        {
            return user.Accounts.Where(account => account.Status == status);
        }

        /// <summary>
        /// Takes in the <see cref="User.Status"/> and returns a denotation of <see cref="User.Status"/>.
        /// </summary>
        /// <param name="user">The user to extract the status from.</param>
        /// <returns>A denotation of <see cref="User.Status"/>.</returns>
        public static string GetUserStatus(this User user)
        {
            string returnStatus = string.Empty;

            switch (user.Status)
            {
                case (Statuses.National):
                    returnStatus = $"Nation ({user.Nationality.Abbreviation})";
                    break;

                case (Statuses.NATO):
                    returnStatus = "NATO";
                    break;

                case (Statuses.Industry):
                    returnStatus = $"Nation ({user.Nationality.Abbreviation})";
                    break;

                case (Statuses.MultinationalOrganisation):
                    returnStatus = $"Other NATO / Non-NATO ({user.MultinationalOrganisation.Abbreviation})";
                    break;

                default:
                    returnStatus = "Unknown";
                    break;
            }

            return returnStatus;
        }

        /// <summary>
        /// Gets a default Delegation (<see cref="Nation"/>) if the <see cref="User"/>'s Nationality is a NATO <see cref="Nation"/>.
        /// </summary>
        /// <param name="user">The user to get the delegation for.</param>
        /// <returns>A <see cref="Nation"/> or null</returns>
        public static Nation TryGetDefaultDelegation(this User user)
        {
            // Existing Users will not necessarily have set their Delegation
            if (user.Delegation != null)
            {
                return user.Delegation;
            }
            else if (user.Nationality.IsNatoNation)
            {
                return user.Nationality;
            }
            else
            {
                return null;
            }
        }
    }
}
