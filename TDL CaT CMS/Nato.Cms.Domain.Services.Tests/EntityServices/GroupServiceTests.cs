using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="GroupService"/> class.
    /// </summary>
    [TestClass]
    public class GroupServiceTests
    {
        /// <summary>
        /// Ensures that providing null to the constructor throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GroupService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var groupService = new GroupService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing null to the <see cref="GroupService.ActivateGroup(User, Group)"/> in placement of the
        /// User parameter, throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ActivateGroup_GivenNullUser_ThrowsArgumentNullException()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            try
            {
                var groupService = new GroupService(mockUnitOfWork.Object);
                groupService.ActivateGroup(null, new Mock<Group>().Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing null to the <see cref="GroupService.ActivateGroup(User, Group)"/> in placement of the
        /// Group parameter, throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ActivateGroup_GivenNullGroup_ThrowsArgumentNullException()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            try
            {
                var groupService = new GroupService(mockUnitOfWork.Object);
                groupService.ActivateGroup(new Mock<User>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("group", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="GroupService.ActivateGroup(User, Group)"/> activates the
        /// new <see cref="Account"/> correctly.
        /// </summary>
        [TestMethod]
        public void ActivateGroup_GivenUserAndGroup_SavesAccount()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var savedAccount = default(Account);

            mockUnitOfWork
                .Setup(unitOfWork => unitOfWork.GetRepository<Account>().Save(It.IsAny<Account>()))
                .Callback<Account>((account) => { savedAccount = account; });

            var group = GroupModels.GetValidGroup();
            var user = UserModels.GetValidUser();

            var groupService = new GroupService(mockUnitOfWork.Object);
            groupService.ActivateGroup(user, group);

            Assert.AreEqual(AccountRole.GroupManager, savedAccount.Role);
            Assert.AreEqual(user, savedAccount.User);
            Assert.AreEqual(AccountStatus.Activated, savedAccount.Status);
            Assert.IsTrue(savedAccount.ReceiveEmailActionNotifications);
            Assert.IsTrue(savedAccount.ReceiveEmailInformationNotifications);
        }

        /// <summary>
        /// Ensure that the <see cref="GroupService.Archive"/> method can archive models.
        /// </summary>
        [TestMethod]
        public void Archive_GivenTrueArchive_Archives()
        {
            var unarchivedGroup = GroupModels.GetValidGroup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { unarchivedGroup });
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            groupService.Archive(unarchivedGroup);

            mockRepository.Verify(repository => repository.Archive(unarchivedGroup, true), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="GroupService.Archive"/> method can unarchive models.
        /// </summary>
        [TestMethod]
        public void Archive_GivenFalseArchive_Unarchives()
        {
            var group = GroupModels.GetValidGroup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { group });
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            groupService.Archive(group, false);

            mockRepository.Verify(repository => repository.Archive(group, false), Times.Once);
        }

        /// <summary>
        /// Ensure that the <see cref="GroupService.GetActiveGroup"/> method returns
        /// the group when an unarchived ID is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveGroup_ActiveId_Returns()
        {
            var expectedGroup = GroupModels.GetValidGroup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { expectedGroup });
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            var group = groupService.GetActiveGroup(expectedGroup.Id);

            Assert.AreEqual(expectedGroup, group);
        }

        /// <summary>
        /// Ensures that <see cref="GroupService.GetActiveGroup"/> throws if
        /// the ID of an archived group is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveGroup_InactiveId_Throws()
        {
            var inactiveGroup = GroupModels.GetValidGroup();
            inactiveGroup.Archived = true;
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                new[] { inactiveGroup });
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            try
            {
                groupService.GetActiveGroup(inactiveGroup.Id);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected, passed.
            }
        }

        /// <summary>
        /// Ensures that <see cref="GroupService.GetActiveGroup"/> throws if
        /// a non-existent ID is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveGroup_NonExistentId_Throws()
        {
            const int nonExistentId = 1234;
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetEmptyMockedRepository<GenericRepository<Group>, Group>();
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            try
            {
                groupService.GetActiveGroup(nonExistentId);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that the <see cref="GroupService.GetInactiveGroups"/> method
        /// only returns archived entities.
        /// </summary>
        [TestMethod]
        public void GetInactiveGroups_ReturnsArchivedOnly()
        {
            var expectedGroup = GroupModels.GetValidGroupMock(2).Object;
            expectedGroup.Archived = true;
            var sampleGroups = new[]
            {
                GroupModels.GetValidGroup(),
                expectedGroup
            };
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(sampleGroups);
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var groupService = new GroupService(mockUnitOfWork.Object);

            var inactiveGroups = groupService.GetInactiveGroups();

            Assert.IsNotNull(inactiveGroups.Single(inactiveGroup => inactiveGroup.Id == expectedGroup.Id));
        }

        /// <summary>
        /// Ensures <see cref="GroupService.GetChildCapabilityTeams"/> throws if passed a null parent
        /// <see cref="Group"/>.
        /// </summary>
        [TestMethod]
        public void GetChildCapabilityTeams_Null_Throws()
        {
            var groupService = new GroupService(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                groupService.GetChildCapabilityTeams(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("parentGroup", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="GroupService.GetChildCapabilityTeams"/> returns a list of child CAT level
        /// <see cref="Group"/> assigned to the passed parent.
        /// </summary>
        [TestMethod]
        public void GetChildCapabilityTeams_Valid_ReturnsChildCatLevel()
        {
            var expectedChildGroup = GroupModels.GetValidGroup();

            var groupWithChildren = GroupModels.GetValidGroup();
            groupWithChildren.Children.Add(expectedChildGroup);

            var groupService = new GroupService(UnitOfWorkMocker.MockUnitOfWork().Object);
            var returnedChildGroups = groupService.GetChildCapabilityTeams(groupWithChildren);

            CollectionAssert.Contains(returnedChildGroups.ToList(), expectedChildGroup);
        }

        /// <summary>
        /// Ensures <see cref="GroupService.GetChildCapabilityTeams"/> does not return any children with a
        /// <see cref="Group.GroupType"/> that is not <see cref="GroupType.CATLevel"/>.
        /// </summary>
        [TestMethod]
        public void GetChildCapabilityTeams_Valid_ReturnsOnlyCatLevel()
        {
            var nonCatLevelGroup = GroupModels.GetValidGroup();
            nonCatLevelGroup.GroupType = GroupType.CAP;

            var groupWithChildren = GroupModels.GetValidGroup();
            groupWithChildren.Children.Add(nonCatLevelGroup);

            var groupService = new GroupService(UnitOfWorkMocker.MockUnitOfWork().Object);
            var returnedChildGroups = groupService.GetChildCapabilityTeams(groupWithChildren);

            CollectionAssert.DoesNotContain(returnedChildGroups.ToList(), nonCatLevelGroup);
        }

        /// <summary>
        /// Ensures <see cref="GroupService.GetChildCapabilityTeams"/> returns an empty non-null enumerable when the
        /// passed parent has no child <see cref="GroupType.CATLevel"/> <see cref="Group"/>s.
        /// </summary>
        [TestMethod]
        public void GetChildCapabilityTeams_Valid_ReturnsEmptyOnNoChildren()
        {
            var groupWithNoChildren = GroupModels.GetValidGroup();
            groupWithNoChildren.Children.Clear();

            var groupService = new GroupService(UnitOfWorkMocker.MockUnitOfWork().Object);
            var returnedChildGroups = groupService.GetChildCapabilityTeams(groupWithNoChildren);

            Assert.IsFalse(returnedChildGroups.Any());
        }
    }
}
