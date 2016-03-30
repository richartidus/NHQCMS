using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Service for working with account permissions.
    /// </summary>
    public class AccountPermissionsService
    {
        /// <summary>
        /// Repository to use when working with account permissions.
        /// </summary>
        private readonly GenericRepository<AccountPermission> m_accountPermissionRepository;

        /// <summary>
        /// Creates a new instance of the Account Permissions Service.
        /// </summary>
        /// <param name="accountPermissionRepository"></param>
        public AccountPermissionsService(GenericRepository<AccountPermission> accountPermissionRepository)
        {
            m_accountPermissionRepository = accountPermissionRepository;
        }

        /// <summary>
        /// Removes existing account permissions and replaces them with new permissions.
        /// </summary>
        /// <param name="targetAccount">The account to change the permissions of.</param>
        /// <param name="newPermissions">The new global permissions to store.</param>
        /// <remarks>Uses transactions, will roll back if exceptions occur.</remarks>
        public void ReplaceAccountPermissions(Account targetAccount, IEnumerable<Permission> newPermissions)
        {
            using (var transaction = m_accountPermissionRepository.BeginTransaction())
            {
                try
                {
                    DeleteExistingAccountPermissions(targetAccount);

                    foreach (var newPermission in newPermissions)
                    {
                        m_accountPermissionRepository.Save(new AccountPermission(targetAccount, newPermission));
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Deletes all current AccountPermissions for an account.
        /// </summary>
        private void DeleteExistingAccountPermissions(Account targetAccount)
        {
            foreach (
                var existingPermissionId in
                    targetAccount.AccountPermissions.Select(permission => permission.Id).ToList())
            {
                m_accountPermissionRepository.Delete(existingPermissionId);
            }
        }
    }
}
