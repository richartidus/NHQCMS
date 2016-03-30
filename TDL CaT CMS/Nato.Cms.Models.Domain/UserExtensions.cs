using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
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
    }
}
