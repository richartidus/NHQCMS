using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Services.GroupServices;
using Nato.Cms.Domain.Repositories;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.Tests.GroupServices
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

            var group = GroupModels.GetValidCapabilityTeam();
            var user = UserModels.GetValidUser();

            var groupService = new GroupService(mockUnitOfWork.Object);
            groupService.ActivateGroup(user, group);

            Assert.AreEqual(Role.GroupManager, savedAccount.Role);
            Assert.AreEqual(user, savedAccount.User);
            Assert.AreEqual(Account.AccountStatus.Activated, savedAccount.Status);
            Assert.IsTrue(savedAccount.RecieveEmailNotifications);
        }
    }
}
