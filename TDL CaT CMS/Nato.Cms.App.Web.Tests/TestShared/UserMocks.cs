using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Security;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
        /// <returns>Mock group repository containing a mocked group.</returns>
        public static Mock<GenericRepository<Group>> GetMockGroupRepoWithGroup(
            bool includeUserInGroup,
            Role accountRole = Role.Administrator)
        {
            var mockGroup = GetMockGroup();
            if (includeUserInGroup)
            {
                mockGroup.Accounts.Add(GetMockAccount(accountRole));
            }

            var mockGroupRepo = new Mock<GenericRepository<Group>> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(groupRepo => groupRepo.Get(1)).Returns(mockGroup);

            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a mock user repository with a mock user in it.
        /// </summary>
        /// <returns>Mock of a UserRepository with a user in it.</returns>
        public static Mock<GenericRepository<User>> GetMockUserRepoWithUser()
        {
            var mockUserRepo = new Mock<GenericRepository<User>> { DefaultValue = DefaultValue.Mock };
            mockUserRepo.Setup(userRepo => userRepo.Get(It.IsAny<Expression<Func<User, bool>>>(), false, false))
                .Returns(new List<User> { GetMockUser() });

            return mockUserRepo;
        }

        /// <summary>
        /// Gets a mock NATO rank or title.
        /// </summary>
        /// <returns>Mock title for Mr.</returns>
        public static NatoRankTitle GetMockNatoRankTitle()
        {
            var mockNatoRankTitle = new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = NatoRankTitle.RankTitle.Title
            };

            return mockNatoRankTitle;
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
                Communities = new List<Community>() { GetMockCommunity() }
            };

            return mockNation;
        }

        /// <summary>
        /// Gets a mock user.
        /// </summary>
        /// <returns>Mock user with same ASP GUID as the mock membership user.</returns>
        public static User GetMockUser()
        {
            var mockUser = new User(1)
            {
                LastName = "Smith",
                FirstName = "John",
                NatoRankTitle = GetMockNatoRankTitle(),
                Nationality = GetMockNation(),
                Status = User.Statuses.Industry,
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
        /// <returns>Mock account for a mock user.</returns>
        public static Account GetMockAccount(Role mockRole = Role.Administrator)
        {
            var mockAccount = new Account(1)
            {
                User = GetMockUser(),
                Approved = true,
                Activated = true,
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
        public static CapabilityTeam GetMockGroup()
        {
            var mockGroup = new CapabilityTeam("TDL CaT", 1)
            {
                Accounts = new List<Account>()
            };

            return mockGroup;
        }

        /// <summary>
        /// Gets a mocked membership user.
        /// </summary>
        /// <returns>Mock membership user.</returns>
        public static MembershipUser GetMockMembershipUser()
        {
            var mockMembershipUser = new Mock<MembershipUser> { DefaultValue = DefaultValue.Mock };
            mockMembershipUser.Setup(user => user.ProviderUserKey).Returns(MOCK_USER_GUID);

            return mockMembershipUser.Object;
        }

        /// <summary>
        /// Gets a mock membership service with a mock user.
        /// </summary>
        /// <returns>Gets a mock membership service with a mock current user in it.</returns>
        public static Mock<IMembershipService> GetMockMembershipService()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            mockMembershipService.Setup(membership => membership.GetUser()).Returns(GetMockMembershipUser());

            return mockMembershipService;
        }
    }
}
