using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocks account permissions for use in tests.
    /// </summary>
    public static class AccountPermissionModels
    {
        /// <summary>
        /// Gets an account permission for use in tests.
        /// </summary>
        /// <param name="account">The account to assign to the permission.</param>
        /// <param name="permission">The permission to assign to the permission</param>
        /// <returns>An account permission for use in tests.</returns>
        public static AccountPermission GetAccountPermission(
            Account account,
            Permission permission)
        {
            return new AccountPermission(account, permission);
        }

        /// <summary>
        /// Gets an account permission for use in tests.
        /// </summary>
        /// <param name="permission">The permission to assign to the permission.</param>
        /// <returns>An account permission for use in tests.</returns>
        public static AccountPermission GetAccountPermission(
            Permission permission)
        {
            return new AccountPermission(AccountModels.GetValidAccount(), permission);
        }

        /// <summary>
        /// Gets a mock account permission for use in tests.
        /// </summary>
        /// <param name="account">The account to assign to the mock permission</param>
        /// <param name="permission">The permission to assign to the mock permission</param>
        /// <returns>A mock account permission for use in tests.</returns>
        public static Mock<AccountPermission> GetMockAccountPermission(
            Account account,
            Permission permission)
        {
            return new Mock<AccountPermission>(account, permission);
        }

        /// <summary>
        /// Gets a mock account permission for use in tests.
        /// </summary>
        /// <param name="permission">The permission to assign to the mock permission</param>
        /// <returns>A mock account permission for use in tests.</returns>
        public static Mock<AccountPermission> GetMockAccountPermission(
            Permission permission)
        {
            return new Mock<AccountPermission>(AccountModels.GetValidAccount(), permission);
        }
    }
}
