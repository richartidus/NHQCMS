using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.GroupServices.AdditionalRolesService
{
    /// <summary>
    /// Unit tests for <see cref="AdditionalAccountRoleService"/>.
    /// </summary>
    [TestClass]
    public class AdditionalRoleServiceTests
    {
        /// <summary>
        /// Unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// <see cref="Account"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Account>> _accountRepo;

        /// <summary>
        /// <see cref="Group"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Group>> _groupRepo;

        /// <summary>
        /// The role model considered valid in tests.
        /// </summary>
        private AccountAdditionalRole _roleModel;

        /// <summary>
        /// The group to be used in tests.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The user to be used in tests.
        /// </summary>
        private User _user;

        /// <summary>
        /// Service for interaction with users.
        /// </summary>
        private Mock<IUserService> _userService;

        /// <summary>
        /// Initialization of the enviornment for testing.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _groupRepo = UnitOfWorkMocker.MockGroupSetup();
            _accountRepo = UnitOfWorkMocker.MockAccountSetup();
            _unitOfWork.RegisterMockRepository(_accountRepo.Object);
            _unitOfWork.RegisterMockRepository(_groupRepo.Object);
            _group = GroupModels.GetValidGroup();
            _user = UserModels.GetValidUser(1);
            _roleModel = new AccountAdditionalRole(_group, _user, AdditionalRole.Chairperson);
            _userService = new Mock<IUserService>();
        }

        /// <summary>
        /// Ensures that if a null unit of work is provided, a <see cref="ArgumentNullException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void AdditionalRoleService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new AdditionalAccountRoleService(null, _userService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if null is provided, a <see cref="ArgumentNullException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void AdditionalRoleService_GivenNullService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new AdditionalAccountRoleService(_unitOfWork.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("userService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="Account"/> is not activated, an exception is thrown.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenNotActivatedAccount_ThrowsModelInvalidException()
        {
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _group.Accounts.First().Status = AccountStatus.AwaitingActivation;
            var roleModel = new AccountAdditionalRole(_group, _user, AdditionalRole.Chairperson);

            try
            {
                service.SaveRole(roleModel);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey($"{nameof(User)}-{_user.Id}"));
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not within the <see cref="Group"/>,
        /// an exception is thrown.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenUserNotWithinGroup_ThrowsModelInvalidException()
        {
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _user = UserModels.GetValidUser(5);
            var roleModel = new AccountAdditionalRole(_group, _user, AdditionalRole.Chairperson);

            try
            {
                service.SaveRole(roleModel);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey($"{nameof(User)}-{_user.Id}"));
            }
        }

        /// <summary>
        /// Ensures that the <see cref="AccountRole"/> is associated to the <see cref="User"/> if
        /// a <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenRoleWithUser_AssociatesRole()
        {
            var savedAccount = default(Account);
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);

            _accountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>(account => { savedAccount = account; });

            service.SaveRole(_roleModel);

            _accountRepo.Verify(repo => repo.Save(It.IsAny<Account>()), Times.Once);
            Assert.AreEqual(savedAccount.AdditionalAccountRole?.Role, AdditionalRole.Chairperson);
        }

        /// <summary>
        /// Ensures that the <see cref="AccountRole"/> is not associated to the <see cref="User"/>
        /// if a <see cref="User"/> is not associated.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenRoleWithNoUser_UnassociatesRole()
        {
            var savedGroup = default(Group);
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _group.Accounts.First().AdditionalAccountRole.Role = AdditionalRole.Chairperson;

            var roleModel = new AccountAdditionalRole(_group, null, AdditionalRole.Chairperson);

            _groupRepo.Setup(repo => repo.Save(It.IsAny<Group>())).Callback<Group>(group => { savedGroup = group; });

            service.SaveRole(roleModel);

            _groupRepo.Verify(repo => repo.Save(It.IsAny<Group>()), Times.Once);
            Assert.IsNull(savedGroup.Accounts.First().AdditionalAccountRole.Role);
        }

        /// <summary>
        /// Ensures that providing no roles to the <see cref="AdditionalAccountRoleService.SaveRoles(IEnumerable{User}, Group, AdditionalRole)"/>
        /// method unassociates all accounts with the role.
        /// </summary>
        [TestMethod]
        public void SaveRoles_GivenNoRoles_UnassociatesAllRoles()
        {
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _group.Accounts.First().AdditionalAccountRole.Role = AdditionalRole.CoChairperson;

            service.SaveRoles(new List<User>(), _group, AdditionalRole.CoChairperson);

            Assert.IsFalse(_group.Accounts.Any(account => account.AdditionalAccountRole.Role == AdditionalRole.CoChairperson));
        }

        /// <summary>
        /// Ensures that if the user is not part of the group, a <see cref="UnauthorizedAccessException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void GetUserForRole_GivenUserNotInGroup_ThrowsUnauthorizedAccessException()
        {
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _userService.Setup(userService => userService.Get(It.IsAny<int>(), false)).Returns(UserModels.GetValidUser());
            var group = new Group("Example Group", 20);

            try
            {
                service.GetUserForRole(group, 1);
                Assert.Fail($"{nameof(UnauthorizedAccessException)} not thrown.");
            }
            catch (UnauthorizedAccessException)
            {
                // Passed.
            }
        }

        /// <summary>
        /// Ensures that if the user is part of the group, it is returned.
        /// </summary>
        [TestMethod]
        public void GetUserForRole_GivenUserInGroup_ReturnsUser()
        {
            var expectedUser = UserModels.GetValidUser(1, new List<Account>() { AccountModels.GetValidAccount() });
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _userService.Setup(userService => userService.Get(It.IsAny<int>(), false)).Returns(expectedUser);

            var group = expectedUser.Accounts.First().Group;

            var user = service.GetUserForRole(group, expectedUser.Id);

            Assert.AreEqual(expectedUser, user);
        }

        /// <summary>
        /// Ensures that if multiple <see cref="User"/> entities are provided,
        /// they are all associated to the <see cref="AccountRole"/>.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenRoleWithUsers_AssociatesRole()
        {
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            var newGroupAccount = new Account(2) { Status = AccountStatus.Activated, User = UserModels.GetValidUser() };
            newGroupAccount.User = UserModels.GetValidUser(2);
            _group.Accounts.Add(newGroupAccount);

            var users = new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2)
            };

            service.SaveRoles(users, _group, AdditionalRole.CoChairperson);

            _accountRepo.Verify(repo => repo.Save(It.IsAny<Account>()), Times.Exactly(2));
            Assert.IsTrue(_group.Accounts.All(account => users.Any(user => user.Id == account.Id) && account.AdditionalAccountRole.Role == AdditionalRole.CoChairperson));
        }
    }
}
