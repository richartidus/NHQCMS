using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the GlobalPermissionRepository.
    /// </summary>
    public static class GlobalPermissionRepository
    {
        /// <summary>
        /// Checks if a role has the passed permission.
        /// </summary>
        /// <param name="globalPermissionRepository">Repository being extended.</param>
        /// <param name="role">The role to check.</param>
        /// <param name="permission">The permission to check the role has.</param>
        /// <returns>True if permission is assigned to role, false otherwise.</returns>
        public static bool RolePermissionExists(
            this GenericRepository<GlobalPermission> globalPermissionRepository, 
            Role role, 
            Permission permission)
        {
            return globalPermissionRepository
                .Get(
                    globalPermission =>
                        globalPermission.Role == role &&
                        globalPermission.Permission == permission)
                .Any();
        }
    }
}
