using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Checks user and account permissions within the CMS.
    /// </summary>
    public class PermissionChecker : IPermissionChecker
    {
        /// <summary>
        /// Repository to use for Account Permission data.
        /// </summary>
        private readonly GenericRepository<AccountPermission> m_accountPermissionRepository;

        /// <summary>
        /// Repository to use for Global Permission data.
        /// </summary>
        private readonly GenericRepository<GlobalPermission> m_globalPermissionRepository;

        /// <summary>
        /// Creates a permission checker using data from passed repositories.
        /// </summary>
        /// <param name="globalPermissionRepository">Repository containing GlobalPermission models.</param>
        /// <param name="accountPermissionRepository">Repository containing AccountPermission models.</param>
        public PermissionChecker(
            GenericRepository<GlobalPermission> globalPermissionRepository,
            GenericRepository<AccountPermission> accountPermissionRepository)
        {
            m_globalPermissionRepository = globalPermissionRepository;
            m_accountPermissionRepository = accountPermissionRepository;
        }

        /// <summary>
        /// Checks if the account has the passed permission.
        /// </summary>
        /// <param name="account">The account to check permissions for.</param>
        /// <param name="permission">The permission to check for.</param>
        /// <returns>True if the account has permission, false otherwise.</returns>
        public bool HasPermission(Account account, Permission permission)
        {
            return AccountHasPermission(account, permission) || RoleHasPermission(account.Role, permission);
        }

        /// <summary>
        /// Requires the account to have the passed permission.
        /// </summary>
        /// <param name="account">The account to check permissions for.</param>
        /// <param name="permission">The permission the account must have.</param>
        /// <exception cref="MissingPermissionException">Thrown if the accounts role does not have permission.</exception>
        /// <exception cref="BasePermissionException">
        /// Thrown if the accounts does not have the permission. All other exceptions inherit from this.
        /// </exception>
        public void RequirePermission(Account account, Permission permission)
        {
            if (!HasPermission(account, permission))
            {
                throw new MissingPermissionException(
                    string.Format(
                        "Account ID: {0} (Role '{1}') does not have the required permission '{2}'.",
                        account.Id,
                        EnumHelper.GetValueDisplayName<Role>(account.Role),
                        EnumHelper.GetValueDisplayName<Permission>(permission)));
            }
        }

        /// <summary>
        /// Gets all permissions associated with an account.
        /// </summary>
        /// <param name="account">The account to get the permissions of.</param>
        /// <returns>All permissions that the account has.</returns>
        public IEnumerable<Permission> GetAllAccountPermissions(Account account)
        {
            return Enum.GetValues(typeof(Permission))
                .Cast<Permission>()
                .Where(permission => HasPermission(account, permission));
        }

        /// <summary>
        /// Checks if an account has the passed permission.
        /// </summary>
        /// <param name="account">The account to check the permissions of.</param>
        /// <param name="permission">The permission to check on the account.</param>
        /// <returns>True if the account has the permission, false otherwise.</returns>
        private bool AccountHasPermission(Account account, Permission permission)
        {
            return m_accountPermissionRepository.AccountPermissionExists(account, permission);
        }

        /// <summary>
        /// Checks if a role has the passed permission.
        /// </summary>
        /// <param name="role">The role to check the permissions of.</param>
        /// <param name="permission">The permission to check on the role.</param>
        /// <returns>True if the role has the permission, false otherwise.</returns>
        private bool RoleHasPermission(Role role, Permission permission)
        {
            return m_globalPermissionRepository.RolePermissionExists(role, permission);
        }
    }
}
