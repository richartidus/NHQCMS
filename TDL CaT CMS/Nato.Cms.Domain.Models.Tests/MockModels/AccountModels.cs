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
        /// <returns>Account that is considered valid in tests.</returns>
        public static Account GetValidAccount(Role role = Role.Administrator)
        {
            const int VALID_ACCOUNT_ID = 1;

            var mockAccount = new Mock<Account>(VALID_ACCOUNT_ID);
            mockAccount.Object.Role = role;
            mockAccount.Object.Status = Account.AccountStatus.Activated;
            mockAccount.SetupGet(account => account.Group).Returns(GroupModels.GetValidCapabilityTeam);
            mockAccount.SetupGet(account => account.User).Returns(UserModels.GetValidUser);
            mockAccount.Object.RecieveEmailNotifications = true;

            return mockAccount.Object;
        }
    }
}
