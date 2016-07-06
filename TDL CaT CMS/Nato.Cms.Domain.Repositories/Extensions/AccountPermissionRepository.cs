using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the AccountPermissionRepository.
    /// </summary>
    public static class AccountPermissionRepository
    {
        /// <summary>
        /// Checks if an <see cref="Account"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="accountPermissionRepository">Repository being extended.</param>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="Account"/> has the <see cref="Permission"/>, false otherwise.</returns>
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
