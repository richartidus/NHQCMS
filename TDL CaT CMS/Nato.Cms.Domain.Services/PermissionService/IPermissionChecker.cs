using Nato.Cms.Domain.Services.PermissionService.Enums;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Interface for permissions checkers to implement.
    /// </summary>
    interface IPermissionChecker
    {
        /// <summary>
        /// Requires the user to have the passed permission.
        /// </summary>
        /// <param name="permission">The permission the user must have.</param>
        /// <exception cref="BasePermissionException">Thrown if the user does not have permission.</exception>
        void RequirePermission(Permission permission);

        /// <summary>
        /// Checks if the user has the passed permission.
        /// </summary>
        /// <param name="permission">The permission to check for.</param>
        /// <returns>True if the user has permission, false otherwise.</returns>
        bool HasPermission(Permission permission);
    }
}
