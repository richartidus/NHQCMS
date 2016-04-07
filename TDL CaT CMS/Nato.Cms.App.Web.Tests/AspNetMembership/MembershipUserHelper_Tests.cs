using System;
using System.Collections.Generic;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.AspNetMembership
{
    /// <summary>
    /// Tests for the UserHelper helper
    /// </summary>
    [TestClass]
    public class MembershipUserHelper_Tests
    {
        /// <summary>
        /// Tests CreateMembershipUser to make sure it doesn't throw any exceptions.
        /// </summary>
        [TestMethod]
        public void CreateMembershipUser_Test()
        {
            var testUsers = new List<User>
            {
                new User
                {
                    Accounts = new List<Account>(),
                    Email = "Ben.Newman@borwell.com",
                    FirstName = "Ben",
                    LastName = "Newman",
                    Organisation = "borwell Ltd.",
                    Position = "Junior Software Engineer"
                },
                new User
                {
                    Accounts = new List<Account>(),
                    Email = "Jack.Madderson@borwell.com",
                    FirstName = "Jack",
                    LastName = "Madderson",
                    Organisation = "borwell Ltd.",
                    Position = "Software Engineer"
                },
                new User
                {
                    Accounts = new List<Account>(),
                    Email = "simon@borwell.com",
                    FirstName = "Simon",
                    LastName = "Green",
                    Organisation = "borwell Ltd.",
                    Position = "Software Engineer"
                }
            };
            var userRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(testUsers);

            foreach (var testUser in testUsers)
            {
                var membershipUserHelper = new MembershipUserHelper(userRepository.Object, GetMembershipService().Object, testUser);
                membershipUserHelper.CreateUser("TestPassword");
            }
        }

        /// <summary>
        /// Gets a mock membership service.
        /// </summary>
        /// <returns>The new mock.</returns>
        private Mock<IMembershipService> GetMembershipService()
        {
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser
                .SetupGet(membershipUser => membershipUser.ProviderUserKey)
                .Returns(default(Guid));

            var mockMembershipService = new Mock<IMembershipService> { DefaultValue = DefaultValue.Mock };
            mockMembershipService
                .Setup(membershipService => membershipService.CreateUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(mockMembershipUser.Object);
            return mockMembershipService;
        }
    }
}
