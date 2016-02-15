using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the AccountPermissionRepository.
    /// </summary>
    public static class AccountPermissionRepository
    {
        /// <summary>
        /// Checks if an account has the passed permission.
        /// </summary>
        /// <param name="accountPermissionRepository">Repository being extended.</param>
        /// <param name="account">The account to check.</param>
        /// <param name="permission">The permission to check the account has.</param>
        /// <returns>True if permission is assigned to account, false otherwise.</returns>
        public static bool AccountPermissionExists(
            this GenericRepository<AccountPermission> accountPermissionRepository, 
            Account account, 
            Permission permission)
        {
            return accountPermissionRepository
                .Get(
                    accountPermission =>
                        accountPermission.Account.Id == account.Id &&
                        accountPermission.Permission == permission)
                .Any();
        }
    }
}
