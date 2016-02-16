using System.Collections.Generic;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Interface for permissions checkers to implement.
    /// </summary>
    public interface IPermissionChecker
    {
        /// <summary>
        /// Requires the account to have the passed permission.
        /// </summary>
        /// <param name="account">The account to check permissions for.</param>
        /// <param name="permission">The permission the account must have.</param>
        /// <exception cref="BasePermissionException">Thrown if the user does not have permission.</exception>
        void RequirePermission(Account account, Permission permission);

        /// <summary>
        /// Checks if the account has the passed permission.
        /// </summary>
        /// <param name="account">The account to check permissions for.</param>
        /// <param name="permission">The permission to check for.</param>
        /// <returns>True if the user has permission, false otherwise.</returns>
        bool HasPermission(Account account, Permission permission);

        /// <summary>
        /// Gets all permissions associated with an account.
        /// </summary>
        /// <param name="account">The account to get the permissions of.</param>
        /// <returns>All permissions that the account has.</returns>
        IEnumerable<Permission> GetAllAccountPermissions(Account account);
    }
}
