using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock account models for use in tests.
    /// </summary>
    public static class AccountModels
    {
        /// <summary>
        /// Gets an enumerable of all mock accounts.
        /// </summary>
        /// <returns>All mock accounts.</returns>
        public static IEnumerable<Account> GetAllMockAccounts()
        {
            var allAccounts = new List<Account>
            {
                GetIndustryTdlCatAccount()
            };

            return allAccounts;
        }

        /// <summary>
        /// Gets a mock account for the mock industry user in UserModels in the mock TDL CaT group.
        /// </summary>
        /// <returns>Mock User account for industry user in TDL CaT.</returns>
        public static Account GetIndustryTdlCatAccount()
        {
            var mockAccount = new Mock<Account>(1);
            mockAccount.SetupGet(account => account.Group).Returns(GroupModels.GetTdlCat);
            mockAccount.SetupGet(account => account.User).Returns(UserModels.GetIndustryUser);
            mockAccount.Object.Role = Account.Roles.User;
            mockAccount.Object.Status = Account.AccountStatus.Activated;
            mockAccount.Object.Activated = true;
            mockAccount.Object.Approved = true;

            return mockAccount.Object;
        }
    }
}
