using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Models.Domain.Tests.MockModels;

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

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(new NhqGroup("Test Group", 0), null);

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
            var group = new NhqGroup("New Test Group", 5);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(group, user, Account.AccountStatus.Activated)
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
            var group = new NhqGroup("New Test Group", 3);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(new NhqGroup("Another Test Group", 6), user, Account.AccountStatus.Activated)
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
            var group = new NhqGroup("New Test Group", 3);
            var nation = new Nation("Test Nation");

            var user = new User(1)
            {
                Nationality = nation
            };

            var accounts = new List<Account>
            {
               GetTestAccount(group, user, Account.AccountStatus.Activated, Role.GroupManager)
            };

            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts).Object;
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>()).Returns(mockGroupRepository);
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);

            Assert.IsFalse(groupHasUsers);
        }

        /// <summary>
        /// Ensure that if the Support Staff group has a group manager, the method returns true.
        /// </summary>
        [TestMethod]
        public void SupportStaffGroupHasGroupManager_GivenGroupWithGroupManager_ReturnsTrue()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var supportStaff = new SupportStaff("Test Support Staff", 1);
            var group = new CapabilityTeam("Test Group", 1) { SupportStaff = supportStaff };
            var groups = new List<Group>
            {
               group
            };

            var userInSupportStaffGroup = UserModels.GetValidUser();
            userInSupportStaffGroup.AssociatedBody = supportStaff;
            var accounts = new List<Account>
            {
                new Account(1) { Group = group, Status = Account.AccountStatus.Activated, Role = Role.GroupManager, User = userInSupportStaffGroup }
            };

            supportStaff.Group = group;
            group.Accounts = accounts;

            var mockAccountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts);
            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groups);
            mockUnitOfWork.RegisterMockRepository(mockAccountRepository.Object);
            mockUnitOfWork.RegisterMockRepository(mockGroupRepository.Object);

            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasManager = requestAccessService.SupportStaffGroupHasGroupManager(supportStaff);

            Assert.IsTrue(groupHasManager);
        }

        /// <summary>
        /// Ensure that if the group does not contain a group manager, false is returned.
        /// </summary>
        [TestMethod]
        public void SupportStaffGroupHasManager_GivenGroupWithoutGroupManager_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var supportStaff = new SupportStaff("Test Support Staff", 1);
            var group = new CapabilityTeam("Test Group", 1) { SupportStaff = supportStaff };
            var groups = new List<Group>
            {
               group
            };

            var accounts = new List<Account>
            {
                new Account(1) { Group = group, Status = Account.AccountStatus.Activated, Role = Role.Administrator, User = UserModels.GetValidUser() },
                new Account(1) { Group = group, Status = Account.AccountStatus.Activated, Role = Role.NatoHeadOfDelegation, User = UserModels.GetValidUser() }
            };

            supportStaff.Group = group;
            group.Accounts = accounts;

            var mockAccountRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts);
            var mockGroupRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(groups);
            mockUnitOfWork.RegisterMockRepository(mockAccountRepository.Object);
            mockUnitOfWork.RegisterMockRepository(mockGroupRepository.Object);

            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasManager = requestAccessService.SupportStaffGroupHasGroupManager(supportStaff);

            Assert.IsFalse(groupHasManager);
        }

        /// <summary>
        /// Ensure that providing null in place of a <see cref="SupportStaff"/> returns false.
        /// </summary>
        [TestMethod]
        public void SupportStaffGroupHasGroupManager_GivenNull_ReturnsFalse()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var requestAccessService = new Services.RequestAccessService.RequestAccessService(mockUnitOfWork.Object);

            var groupHasUsers = requestAccessService.SupportStaffGroupHasGroupManager(null);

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
        private Account GetTestAccount(Group group, User user, Account.AccountStatus accountStatus, Role accountRole = default(Role))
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
