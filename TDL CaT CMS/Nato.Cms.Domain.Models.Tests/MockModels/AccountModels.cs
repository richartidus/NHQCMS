using System;
using System.Collections.Generic;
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
        /// <param name="validAccountId">Unique identifer for the account.</param>
        /// <returns>Account that is considered valid in tests.</returns>
        public static Account GetValidAccount(AccountRole role = AccountRole.GroupManager, int validAccountId = 1)
        {
            return GetValidAccountMock(role, validAccountId).Object;
        }

        /// <summary>
        /// Gets an account mock which is considered to be valid in tests.
        /// </summary>
        /// <param name="role">Role that is to be associated to the user.</param>
        /// <param name="validAccountId">The unique identifier for the account.</param>
        /// <returns>Mock account that is considered valid in tests.</returns>
        public static Mock<Account> GetValidAccountMock(AccountRole role = AccountRole.GroupManager, int validAccountId = 1)
        {
            var mockAccount = new Mock<Account>(validAccountId);
            mockAccount.SetupAllProperties();
            mockAccount.Object.Role = role;
            mockAccount.Object.Status = AccountStatus.Activated;
            mockAccount.SetupGet(account => account.Group).Returns(GroupModels.GetValidGroup);
            mockAccount.SetupGet(account => account.User).Returns(UserModels.GetValidUser());
            mockAccount.Object.RecieveEmailActionNotifications = true;
            mockAccount.Object.RecieveEmailInformationNotifications = true;

            return mockAccount;
        }

        /// <summary>
        /// Creates a account/user that is associated to a group.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to associate to.</param>
        /// <param name="accountRole">The<see cref="AccountRole"/> to use.</param>
        /// <param name="id">The account/user identifier to use.</param>
        /// <returns>The populated account.</returns>
        public static Account CreateUserAccountLinkedToGroup(Group group, AccountRole accountRole = AccountRole.GroupManager, int id = 1)
        {
            var mockAccount = AccountModels.GetValidAccountMock(accountRole, id);

            // Create a new user with a link to the mock account.
            var newUser = UserModels.GetValidUser(id, new List<Account> { mockAccount.Object });
            newUser.AspNetMembershipId = Guid.NewGuid();

            switch (accountRole)
            {
                case AccountRole.User:
                    newUser.Email = $"{id}.user@nato.systems.ltd";
                    break;
                case AccountRole.HeadOfDelegation:
                    newUser.Email = $"{id}.head.of.delegation@nato.systems.ltd";
                    break;
                case AccountRole.GroupManager:
                    newUser.Email = $"{id}.group.manger@nato.systems.ltd";
                    break;
                case AccountRole.Administrator:
                    newUser.Email = $"{id}.administrator@nato.systems.ltd";
                    break;
            }

            // Setup the mock account to return the new user/group.
            mockAccount.SetupGet(account => account.User).Returns(newUser);
            mockAccount.SetupGet(account => account.Group).Returns(group);

            // Add the mock account to the group accounts list.
            group.Accounts.Add(mockAccount.Object);

            return mockAccount.Object;
        }
    }
}
