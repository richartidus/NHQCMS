using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Checks user and account permissions within the CMS.
    /// </summary>
    public class PermissionChecker : IPermissionChecker
    {
        /// <summary>
        /// Repository to use for <see cref="GlobalPermission"/> data.
        /// </summary>
        private readonly GenericRepository<GlobalPermission> _globalPermissionRepository;

        /// <summary>
        /// Repository to use for <see cref="AccountPermission"/>n data.
        /// </summary>
        private readonly GenericRepository<AccountPermission> _accountPermissionRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionChecker"/> class.
        /// </summary>
        /// <param name="globalPermissionRepository">Repository containing <see cref="GlobalPermission"/> models.</param>
        /// <param name="accountPermissionRepository">Repository containing <see cref="AccountPermission"/> models.</param>
        public PermissionChecker(
            GenericRepository<GlobalPermission> globalPermissionRepository,
            GenericRepository<AccountPermission> accountPermissionRepository)
        {
            _globalPermissionRepository = globalPermissionRepository;
            _accountPermissionRepository = accountPermissionRepository;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionChecker"/> class.
        /// </summary>
        protected PermissionChecker()
        {
        }

        /// <summary>
        /// Checks if an <see cref="Account"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="Account"/> has the <see cref="Permission"/>, false otherwise.</returns>
        public bool HasPermission(Account account, Permission permission)
        {
            return AccountHasPermission(account, permission) || PermissionRoleHasPermission(account, permission);
        }

        /// <summary>
        /// Checks if the given <see cref="AccountRole"/> has the given <see cref="Permission"/>.
        /// </summary>
        /// <param name="role">The <see cref="PermissionRole"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has the given <see cref="Permission"/>.</returns>
        public bool RoleHasPermission(PermissionRole role, Permission permission)
        {
            return AccountRoleHasPermission(role, permission);
        }

        /// <summary>
        /// Requires the <see cref="Account"/> to have the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> that the <see cref="Account"/> must have.</param>
        /// <exception cref="MissingPermissionException">Thrown if the <see cref="Account"/> does not have the required <see cref="Permission"/>.</exception>
        public void RequirePermission(Account account, Permission permission)
        {
            if (HasPermission(account, permission) == false)
            {
                throw new MissingPermissionException(
                    string.Format(
                        "Account ID: {0} (Role '{1}') does not have the required permission '{2}'.",
                        account.Id,
                        EnumHelper.GetValueDisplayName<PermissionRole>(account.AccountPermissionRole()),
                        EnumHelper.GetValueDisplayName<Permission>(permission)));
            }
        }

        /// <summary>
        /// Gets all <see cref="Permission"/>s associated with an <see cref="Account"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to get the <see cref="Permission"/>s for.</param>
        /// <returns>All <see cref="Permission"/> that the <see cref="Account"/> has.</returns>
        public IEnumerable<Permission> GetAllAccountPermissions(Account account)
        {
            return Enum.GetValues(typeof(Permission))
                .Cast<Permission>()
                .Where(permission => HasPermission(account, permission));
        }

        /// <summary>
        /// Checks if an <see cref="Account"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="Account"/> has the <see cref="Permission"/>, false otherwise.</returns>
        private bool AccountHasPermission(Account account, Permission permission)
        {
            return _accountPermissionRepository.AccountPermissionExists(account, permission);
        }

        /// <summary>
        /// Checks if a <see cref="PermissionRole"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has the <see cref="Permission"/>, false otherwise.</returns>
        private bool PermissionRoleHasPermission(Account account, Permission permission)
        {
            return _globalPermissionRepository.RolePermissionExists(account.AccountPermissionRole(), permission);
        }

        /// <summary>
        /// Checks if the given <see cref="PermissionRole"/> has the given <see cref="Permission"/>.
        /// </summary>
        /// <param name="role">The <see cref="PermissionRole"/> to check</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has the <see cref="Permission"/>.</returns>
        private bool AccountRoleHasPermission(PermissionRole role, Permission permission)
        {
            return _globalPermissionRepository.RolePermissionExists(role, permission);
        }
    }
}
