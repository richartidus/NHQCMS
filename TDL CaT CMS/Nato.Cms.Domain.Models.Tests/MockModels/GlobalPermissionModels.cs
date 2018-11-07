using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked global permissions for use in tests.
    /// </summary>
    public static class GlobalPermissionModels
    {
        /// <summary>
        /// Gets a global permission for use in tests.
        /// </summary>
        /// <param name="permission">The permission to set to the entity.</param>
        /// <param name="role">The role to assign to the entity</param>
        /// <returns>A global permission for use in tests.</returns>
        public static GlobalPermission GetGlobalPermission(
            Permission permission,
            PermissionRole role = PermissionRole.User)
        {
            return new GlobalPermission(role, permission);
        }

        /// <summary>
        /// Gets a mock global permission for use in tests.
        /// </summary>
        /// <param name="permission">The permission to assign to the mock entity.</param>
        /// <param name="role">The role to assign to the mock entity.</param>
        /// <returns>A mock global permission.</returns>
        public static Mock<GlobalPermission> GetMockGlobalPermission(
            Permission permission,
            PermissionRole role = PermissionRole.User)
        {
            return new Mock<GlobalPermission>(role, permission);
        }
    }
}
