using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Tests.TestShared
{
    internal static class UserMocks
    {
        /// <summary>
        /// GUID to use for the mock users.
        /// </summary>
        public const string MOCK_USER_GUID = "12341234-1234-1234-1234-123412341234";

        /// <summary>
        /// Gets a mock group repository with a mocked group in it.
        /// </summary>
        /// <param name="includeUserInGroup">Whether the mock group should include a mock account.</param>
        /// <param name="accountRole">The <see cref="AccountRole"/> to use.</param>
        /// <param name="accountId">The account identifier to use.</param>
        /// <returns>Mock group repository containing a mocked group.</returns>
        public static Mock<GenericRepository<Group>> GetMockGroupRepoWithGroup(
            bool includeUserInGroup,
            AccountRole accountRole = AccountRole.GroupManager,
            int accountId = 1)
        {
            var mockGroup = GetMockGroup();
            if (includeUserInGroup)
            {
                mockGroup.Accounts.Add(GetMockAccount(accountRole, accountId));
            }

            var mockGroupRepo = new Mock<GenericRepository<Group>> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(groupRepo => groupRepo.Get(1)).Returns(mockGroup);

            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a mock user repository with a mock user in it.
        /// </summary>
        /// <returns>Mock of a UserRepository with a user in it.</returns>
        /// <param name="status">Status of the user to populate the repository with.</param>
        public static Mock<GenericRepository<User>> GetMockUserRepoWithUser(Statuses status = Statuses.Industry)
        {
            var mockUserRepo = new Mock<GenericRepository<User>> { DefaultValue = DefaultValue.Mock };
            mockUserRepo.Setup(userRepo => userRepo.Get(It.IsAny<Expression<Func<User, bool>>>(), false, false))
                .Returns(new List<User> { GetMockUser(status) });

            return mockUserRepo;
        }

        /// <summary>
        /// Gets a mock community.
        /// </summary>
        /// <returns>Mock community for NATO Full.</returns>
        public static Community GetMockCommunity()
        {
            var mockCommunity = new Community("NATO Full", "NATO", 1);

            return mockCommunity;
        }

        /// <summary>
        /// Gets a mock nation.
        /// </summary>
        /// <returns>Mock nation for the United Kingdom.</returns>
        public static Nation GetMockNation()
        {
            var mockNation = new Nation("United Kingdom", 1)
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "UK",
                Communities = new List<Community> { GetMockCommunity() }
            };

            return mockNation;
        }

        /// <summary>
        /// Gets a mock user.
        /// </summary>
        /// <returns>Mock user with same ASP GUID as the mock membership user.</returns>
        /// <param name="status">Status of the mock user.</param>
        /// <param name="userId">The user identifier to use.</param>
        public static User GetMockUser(Statuses status = Statuses.Industry, int userId = 1)
        {
            var mockUser = new User(userId)
            {
                LastName = "Smith",
                FirstName = "John",
                NatoRankTitle = NatoRankTitleModels.GetValidTitle(),
                Nationality = GetMockNation(),
                Status = status,
                Email = "john@smith.com",
                AspNetMembershipId = new Guid(MOCK_USER_GUID),
                AddressLine2 = "1A",
                AddressLine3 = "Main Street",
                City = "Johnsville",
                State = "Johnshire",
                ZipCode = "AB12 3CD",
                Country = GetMockNation()
            };

            return mockUser;
        }

        /// <summary>
        /// Gets a mock account.
        /// </summary>
        /// <param name="mockRole">The <see cref="AccountRole"/> to use.</param>
        /// <param name="accountId">The account identifier to use.</param>
        /// <returns>Mock account for a mock user.</returns>
        public static Account GetMockAccount(AccountRole mockRole = AccountRole.GroupManager, int accountId = 1)
        {
            var mockAccount = new Account(accountId)
            {
                User = GetMockUser(Statuses.Industry, accountId),
                Approved = true,
                Status = AccountStatus.Activated,
                Role = mockRole
            };

            var mockGroup = GetMockGroup();
            mockGroup.Accounts.Add(mockAccount);
            mockAccount.Group = mockGroup;

            return mockAccount;
        }

        /// <summary>
        /// Gets a mock group.
        /// </summary>
        /// <returns>Mocked group for TDL CaT.</returns>
        public static Group GetMockGroup()
        {
            var mockGroup = new Group("TDL CaT", 1)
            {
                Accounts = new List<Account>()
            };

            return mockGroup;
        }
    }
}
