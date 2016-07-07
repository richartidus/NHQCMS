using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock account models for use in tests.
    /// </summary>
    public static class AccountModels
    {
        /// <summary>
        /// Gets an account which is considered to be valid in tests.
        /// </summary>
        /// <param name="role">Role that is to be associated to the user.</param>
        /// <returns>Account that is considered valid in tests.</returns>
        public static Account GetValidAccount(AccountRole role = AccountRole.GroupManager)
        {
            return GetValidAccountMock(role).Object;
        }

        /// <summary>
        /// Gets an account mock which is considered to be valid in tests.
        /// </summary>
        /// <param name="role">Role that is to be associated to the user.</param>
        /// <returns>Mock account that is considered valid in tests.</returns>
        public static Mock<Account> GetValidAccountMock(AccountRole role = AccountRole.GroupManager)
        {
            const int validAccountId = 1;

            var mockAccount = new Mock<Account>(validAccountId);
            mockAccount.SetupAllProperties();
            mockAccount.Object.Role = role;
            mockAccount.Object.Status = AccountStatus.Activated;
            mockAccount.SetupGet(account => account.Group).Returns(GroupModels.GetValidCapabilityTeam);
            mockAccount.SetupGet(account => account.User).Returns(UserModels.GetValidUser());
            mockAccount.Object.RecieveEmailNotifications = true;

            return mockAccount;
        }
    }
}
