using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="Group"/> class.
    /// </summary>
    public static class GroupExtensions
    {
        /// <summary>
        /// Gets a users account for the group.
        /// </summary>
        /// <param name="group">The group to get the user account for.</param>
        /// <param name="user">The user to get the group account for.</param>
        /// <returns>The users account for the group.</returns>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user does not have an account for the group.</exception>
        public static Account GetAccountForUser(this Group group, User user)
        {
            var userAccount = group.Accounts.FirstOrDefault(account => account.User.Id == user.Id);

            if (userAccount == null)
            {
                throw new GroupAccountNotFoundException(
                    string.Format(
                        "Account for User ID: {0} | Group ID: {1} could not be found.",
                        user.Id,
                        group.Id));
            }

            return userAccount;
        }

        /// <summary>
        /// Checks to see if the user has an activated account with the passed role in the passed group.
        /// </summary>
        /// <param name="group">The group to check for an account.</param>
        /// <param name="user">The user to check for an account for.</param>
        /// <param name="role">The role the user needs to have.</param>
        /// <returns>True if the user is in the group with an active account and the specified role, false otherwise.</returns>
        public static bool IsActiveInGroupWithRole(this Group group, User user, Role role)
        {
            var groupAccount = group.Accounts.Any(
                account => group.IsActiveInGroup(user)
                && account.Role == role);

            return groupAccount;
        }

        /// <summary>
        /// Checks to see if the user has the passed role in the passed group.
        /// </summary>
        /// <param name="group">The group to get the users role from.</param>
        /// <param name="user">The user to check whether has a role in the group.</param>
        /// <param name="role">The role to check for.</param>
        /// <returns>True if the user has the role in the group, false otherwise.</returns>
        public static bool UserHasRoleInGroup(this Group group, User user, Role role)
        {
            var groupAccount = group.Accounts.Where(
                account => account.User.Id == user.Id
                && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.Role).FirstOrDefault();

            return groupAccount == role;
        }

        /// <summary>
        /// Checks to see if the group has an activated account for the provided user.
        /// </summary>
        /// <param name="group">Group to check whether user is active in.</param>
        /// <param name="user">The user to check for an account.</param>
        /// <returns>True if the user is in the group with an active account, false otherwise.</returns>
        public static bool IsActiveInGroup(this Group group, User user)
        {
            var accountExists = group.Accounts.Any(
                account => account.User.Id == user.Id
                && account.Status == Account.AccountStatus.Activated);

            return accountExists;
        }

        /// <summary>
        /// Gets a list of document owners which have an active Head of Delegation within the group.
        /// </summary>
        /// <param name="group">The group to get document owners with HoDs.</param>
        /// <returns>List of document owners which have an active Head of Delegation.</returns>
        public static IEnumerable<DocumentOwner> GetDocumentOwnersWithActiveHods(this Group group)
        {
            var documentOwners = group.Accounts
                .Where(account =>
                    account.Status == Account.AccountStatus.Activated
                    && account.Role.IsHeadOfDelegation())
                .Select(account => account.User.GetParticipatingEntity())
                .Distinct();

            return documentOwners;
        }

        /// <summary>
        /// Gets a list of active Head of Delegation users, based on the document owner provided.
        /// </summary>
        /// <param name="group">Group to retrieve Head of Delegation users for.</param>
        /// <param name="participatingEntity">Participating to retrieve Head of Delegation users for.</param>
        /// <returns>Active Head of Delegation users, based on the document owner provided.</returns>
        public static IEnumerable<User> GetHeadOfDelegations(this Group group, DocumentOwner participatingEntity)
        {
            var headOfDelegationAccounts = group.Accounts
                .Where(account =>
                    account.Status == Account.AccountStatus.Activated
                    && account.Role.IsHeadOfDelegation()
                    && account.User.GetParticipatingEntity().Equals(participatingEntity))
                .Select(account => account.User);

            return headOfDelegationAccounts;
        }

        /// <summary>
        /// Gets the managers for the passed group.
        /// </summary>
        /// <param name="group">The group to get managers for.</param>
        /// <returns>List of Users for group managers.</returns>
        public static List<User> GetGroupManagers(this Group group)
        {
            var groupManagerAccounts = group.Accounts
                .Where(account =>
                    account.Role == Role.GroupManager
                    && Equals(account.Group, group)
                    && account.Status == Account.AccountStatus.Activated)
                .Select(account => account.User)
                .ToList();

            return groupManagerAccounts;
        }

        /// <summary>
        /// Returns a boolean value indicating whether the provided group has active <see cref="Role.GroupManager"/>
        /// accounts.
        /// </summary>
        /// <param name="group">Group to determine whether active <see cref="Role.GroupManager"/> accounts exist for.</param>
        /// <returns>Boolean value indicating whether the provided group has active <see cref="Role.GroupManager"/>.</returns>
        public static bool HasActiveGroupManager(this Group group)
        {
            return GetGroupManagers(group).Any();
        }

        /// <summary>
        /// Returns a boolean value indicating whether the group has an Active <see cref="Role.NatoHeadOfDelegation"/> of a specified
        /// document owner.
        /// </summary>
        /// <param name="group">The group to get document owners with HoDs.</param>
        /// <param name="documentOwner">The Document Owner that the HoDs must be for.</param>
        /// <returns>Boolean value indicating whether the group has an Active <see cref="Role.NatoHeadOfDelegation"/> of a specified
        /// document owner.</returns>
        public static bool HasActiveHod(this Group group, DocumentOwner documentOwner)
        {
            return GetDocumentOwnersWithActiveHods(group).Contains(documentOwner);
        }

        /// <summary>
        /// Checks whether the support staff team for the group has an active Group Manager.
        /// </summary>
        /// <param name="group">Group containing the support staff team to check for managers in.</param>
        /// <returns>True if there is an active manager, false otherwise.</returns>
        public static bool SupportStaffHasManager(this Group group)
        {
            return group.Accounts.Any(account =>
                account.User.AssociatedBody != null
                && account.User.AssociatedBody.Equals(group.SupportStaff)
                && account.Status == Account.AccountStatus.Activated
                && account.Role == Role.GroupManager);
        }
    }
}
