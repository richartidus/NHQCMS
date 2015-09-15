using System;
using System.Linq;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Data;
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
        /// Repository to use for Global Permission data.
        /// </summary>
        private readonly GenericRepository<GlobalPermission> m_globalPermissionRepository;

        /// <summary>
        /// Creates a permission checker using data from passed repositories.
        /// </summary>
        /// <param name="globalPermissionRepository">Repository containing GlobalPermission models.</param>
        public PermissionChecker(GenericRepository<GlobalPermission> globalPermissionRepository)
        {
            m_globalPermissionRepository = globalPermissionRepository;
        }

        /// <summary>
        /// Checks if an account has a specific permission.
        /// </summary>
        /// <param name="account">The account to check.</param>
        /// <param name="permission">The permission to check for.</param>
        public void RequirePermission(Account account, Permission permission)
        {
            if (!m_globalPermissionRepository.RolePermissionExists(account.Role, permission))
            {
                throw new RolePermissionException(string.Format(
                    "Role '{0}' (Account ID: {1}) does not have the required permission '{2}'.",
                    EnumHelper.GetValueDisplayName<Account.Roles>(account.Role), account.Id,
                    EnumHelper.GetValueDisplayName<Permission>(permission)));
            }
        }

        public bool HasPermission(Permission permission)
        {
            throw new NotImplementedException();
        }
    }
}
