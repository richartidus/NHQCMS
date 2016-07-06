using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the GlobalPermissionRepository.
    /// </summary>
    public static class GlobalPermissionRepository
    {
        /// <summary>
        /// Checks if a <see cref="PermissionRole"/> has the required <see cref="Permission"/>.
        /// </summary>
        /// <param name="globalPermissionRepository">Repository being extended.</param>
        /// <param name="permissionRole">The <see cref="PermissionRole"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>True if the <see cref="PermissionRole"/> has the <see cref="Permission"/>, false otherwise.</returns>
        public static bool RolePermissionExists(
            this GenericRepository<GlobalPermission> globalPermissionRepository,
            PermissionRole? permissionRole,
            Permission permission)
        {
            var returnValue = false;

            if (permissionRole.HasValue)
            {
                returnValue = globalPermissionRepository
                    .Get(
                        globalPermission =>
                            globalPermission.Role == permissionRole.Value &&
                            globalPermission.Permission == permission)
                    .Any();
            }

            return returnValue;
        }
    }
}
