using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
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
    public class AdditionalAccountRoleServiceTests
    {
        /// <summary>
        /// Unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// <see cref="AdditionalAccountRole"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<AdditionalAccountRole>> _additionalAccountRepo;

        /// <summary>
        /// <see cref="Account"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Account>> _accountRepo;

        /// <summary>
        /// <see cref="Group"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Group>> _groupRepo;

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
        /// Initialization of the environment for testing.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork()
                .WithRepository(UnitOfWorkMocker.MockAdditionalAccountRoleRepo);
            _groupRepo = UnitOfWorkMocker.MockGroupSetup();
            _accountRepo = UnitOfWorkMocker.MockAccountSetup();
            _additionalAccountRepo = UnitOfWorkMocker.MockAdditionalAccountRoleRepo();
            _unitOfWork.RegisterMockRepository(_accountRepo.Object);
            _unitOfWork.RegisterMockRepository(_groupRepo.Object);
            _unitOfWork.RegisterMockRepository(_additionalAccountRepo.Object);
            _group = GroupModels.GetValidGroup();
            _user = UserModels.GetValidUser(1);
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
            _group = new Group("Example Group");
            var account = AccountModels.CreateUserAccountLinkedToGroup(_group, AccountRole.User, 1);
            account.Status = AccountStatus.AwaitingActivation;

            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);

            try
            {
                service.UpdateRoleForUser(AdditionalRole.Chairperson, _group, UserModels.GetValidUserWithAccount());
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
            _group = new Group("Example Group", 1);
            var account = AccountModels.CreateUserAccountLinkedToGroup(_group, AccountRole.User, 1);
            account.AdditionalAccountRole = _additionalAccountRepo.Object.Get(5);

            _group.Accounts.First().AdditionalAccountRole = _additionalAccountRepo.Object.Get(5);

            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            _user = UserModels.GetValidUserWithAccount();

            try
            {
                service.UpdateRoleForUser(AdditionalRole.Chairperson, _group, _user);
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

            service.UpdateRoleForUser(AdditionalRole.Chairperson, _group, _user);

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
            var savedRole = default(AdditionalAccountRole);
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);

            var requestedRole = _additionalAccountRepo.Object.Get(1);
            var accountMock = new Account() { Group = _group };
            requestedRole.Accounts = new List<Account>() { accountMock };

            _additionalAccountRepo.Setup(repo => repo.Save(It.IsAny<AdditionalAccountRole>())).Callback<AdditionalAccountRole>(role => { savedRole = role; });

            service.UpdateRoleForUser(AdditionalRole.Chairperson, _group, null);

            _additionalAccountRepo.Verify(repo => repo.Save(It.IsAny<AdditionalAccountRole>()), Times.Once);
            Assert.IsFalse(savedRole.Accounts.Any());
        }

        /// <summary>
        /// Ensures that providing no roles to the <see cref="AdditionalAccountRoleService.UpdateRoleForUsers(AdditionalRole, Group, IEnumerable{User})"/>
        /// method unassociated all accounts with the role.
        /// </summary>
        [TestMethod]
        public void SaveRoles_GivenNoRoles_UnassociatesAllRoles()
        {
            _group = GroupModels.GetValidGroup();
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);

            var role = _additionalAccountRepo.Object.Get(2);
            var accountMock = new Account() { Group = _group };
            role.Accounts = new List<Account>() { accountMock };

            service.UpdateRoleForUsers(AdditionalRole.CoChairperson, _group, new List<User>());

            _additionalAccountRepo.Verify(repo => repo.Save(
                It.Is<AdditionalAccountRole>(accountRole => accountRole.Role == AdditionalRole.CoChairperson && accountRole.Accounts.Any() == false)));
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
            _group = new Group("New Group", 1);
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            var linkedAccount = AccountModels.CreateUserAccountLinkedToGroup(_group);

            var users = new List<User>()
            {
                UserModels.GetValidUserWithAccount(),
                UserModels.GetValidUserWithAccount()
            };

            service.UpdateRoleForUsers(AdditionalRole.CoChairperson, _group, users);

            _accountRepo.Verify(repo => repo.Save(It.IsAny<Account>()), Times.Exactly(2));
            Assert.IsTrue(_group.Accounts.All(account => users.Any(user => user.Id == account.Id) && account.AdditionalAccountRole.Role == AdditionalRole.CoChairperson));
        }

        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole"/> that is invalid produces a
        /// <see cref="EntityNotFoundException"/>.
        /// </summary>
        [TestMethod]
        public void GetRole_GivenInvalidRole_ThrowsEntityNotFoundException()
        {
            var invalidRole = (AdditionalRole)10001;
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);
            try
            {
                var role = service.GetRole(invalidRole);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException exception)
            {
                Assert.AreEqual("Additional Role not found.", exception.Message);
            }
        }

        /// <summary>
        /// Ensures that providing a valid <see cref="AdditionalRole"/> returns an entity with
        /// the correct <see cref="AdditionalRole"/> applied.
        /// </summary>
        [TestMethod]
        public void GetRole_GivenValidRole_ReturnsEntity()
        {
            var role = AdditionalRole.Secretary;
            var service = new AdditionalAccountRoleService(_unitOfWork.Object, _userService.Object);

            var entity = service.GetRole(role);

            Assert.AreEqual(role, entity.Role);
        }
    }
}
