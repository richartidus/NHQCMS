using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;

namespace Nato.Cms.Domain.Services.Tests.RequestAccessService
{
    /// <summary>
    /// Tests for the <see cref="RequestAccessService"/> class.
    /// </summary>
    [TestClass]
    public class RequestAccessServiceTests
    {
        /// <summary>
        /// Test that being provided a null value for the <see cref="Group"/> parameter returns false.
        /// </summary>
        [TestMethod]
        public void GroupHasUsers_GivenNullGroup_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(null, new Nation("Test Nation"));

            Assert.IsFalse(groupHasUsers);
        }

        /// <summary>
        /// Test that being provided a null value for the <see cref="Nation"/> parameter returns false.
        /// </summary>
        [TestMethod]
        public void GroupHasUsers_GivenNullNation_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(new Group("Test Group", 0), null);

            Assert.IsFalse(groupHasUsers);
        }

        /// <summary>
        /// Test that when a user is present of the specified <see cref="Nation"/> and <see cref="Group"/>, the method
        /// returns true.
        /// </summary>
        [TestMethod]
        public void GroupHasUsers_GivenNationAndGroupWithCorrectSample_ReturnsTrue()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var group = new Group("New Test Group", 5);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(group, user, AccountStatus.Activated)
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts).Object;
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(mockGroupRepository);
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);

            Assert.IsTrue(groupHasUsers);
        }

        /// <summary>
        /// Test that when a group does not contain a user within a specific nation, the method returns false.
        /// </summary>
        [TestMethod]
        public void GroupHasUsers_GivenNationAndGroupWithIncorrectSample_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var group = new Group("New Test Group", 3);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(new Group("Another Test Group", 6), user, AccountStatus.Activated)
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts).Object;
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(mockGroupRepository);
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);

            Assert.IsFalse(groupHasUsers);
        }

        /// <summary>
        /// Test that when a group does contain a user within a specific nation but they are Group Manager, the method returns false.
        /// </summary>
        [TestMethod]
        public void GroupHasUsers_GivenNationAndGroupWithCorrectSampleHoD_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var group = new Group("New Test Group", 3);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(group, user, AccountStatus.Activated, AccountRole.GroupManager)
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts).Object;
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(mockGroupRepository);
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);

            Assert.IsFalse(groupHasUsers);
        }

        /// <summary>
        /// Ensure that providing null as a constructor argument throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void RequestAccessService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var requestAccessService = new Services.RequestAccessService.RequestAccessService(null);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Retrieve a test <see cref="Account"/> class for use within the test scenario.
        /// </summary>
        /// <param name="group">Group that the account is linked to.</param>
        /// <param name="user">User that the account is linked to.</param>
        /// <param name="accountStatus">The current status of the account.</param>
        /// <param name="accountRole">Role that the account is linked to.</param>
        /// <returns>A test <see cref="Account"/> class.</returns>
        private Account GetTestAccount(Group group, User user, AccountStatus accountStatus, AccountRole accountRole = default(AccountRole))
        {
            return new Account
            {
                Group = group,
                User = user,
                Status = accountStatus,
                Role = accountRole
            };
        }
    }
}
