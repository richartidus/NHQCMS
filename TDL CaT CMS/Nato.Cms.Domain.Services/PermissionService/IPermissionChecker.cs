using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Interface for permissions checkers to implement.
    /// </summary>
    public interface IPermissionChecker
    {
        /// <summary>
        /// Checks if an <see cref="Account"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="Account"/> has the <see cref="Permission"/>, false otherwise.</returns>
        bool HasPermission(Account account, Permission permission);

        /// <summary>
        /// Checks if the given <see cref="AccountRole"/> has the given <see cref="Permission"/>.
        /// </summary>
        /// <param name="role">The <see cref="PermissionRole"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has the given <see cref="Permission"/>.</returns>
        bool RoleHasPermission(PermissionRole role, Permission permission);

        /// <summary>
        /// Requires the <see cref="Account"/> to have the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> that the <see cref="Account"/> must have.</param>
        /// <exception cref="MissingPermissionException">Thrown if the <see cref="Account"/> does not have the required <see cref="Permission"/>.</exception>
        void RequirePermission(Account account, Permission permission);

        /// <summary>
        /// Gets all <see cref="Permission"/>s associated with an <see cref="Account"/>.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to get the <see cref="Permission"/>s for.</param>
        /// <returns>All <see cref="Permission"/> that the <see cref="Account"/> has.</returns>
        IEnumerable<Permission> GetAllAccountPermissions(Account account);
    }
}
