using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.GroupServices.AdditionalRolesService
{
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
        /// The role model considered valid in tests.
        /// </summary>
        private AdditionalAccountRole _roleModel;

        /// <summary>
        /// The group to be used in tests.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The user to be used in tests.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initialization of the enviornment for testing.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _accountRepo = UnitOfWorkMocker.MockAccountSetup();
            _unitOfWork.RegisterMockRepository(_accountRepo.Object);
            _group = GroupModels.GetValidGroup();
            _user = UserModels.GetValidUser(1);
            _roleModel = new AdditionalAccountRole(_group, _user, AccountRole.Chairperson);
        }

        /// <summary>
        /// Ensures that if null is provided, a <see cref="ArgumentNullException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void AdditionalRoleService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var service = new AdditionalRoleService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="Account"/> is not activated, an exception is thrown.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenNotActivatedAccount_ThrowsModelInvalidException()
        {
            var service = new AdditionalRoleService(_unitOfWork.Object);
            _group.Accounts.First().Status = AccountStatus.AwaitingActivation;
            var roleModel = new AdditionalAccountRole(_group, _user, AccountRole.Chairperson);

            try
            {
                service.SaveRole(roleModel);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(User)));
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="User"/> is not within the <see cref="Group"/>,
        /// an exception is thrown.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenUserNotWithinGroup_ThrowsModelInvalidException()
        {
            var service = new AdditionalRoleService(_unitOfWork.Object);
            _user = UserModels.GetValidUser(5);
            var roleModel = new AdditionalAccountRole(_group, _user, AccountRole.Chairperson);

            try
            {
                service.SaveRole(roleModel);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(User)));
            }
        }

        /// <summary>
        /// Ensures that if the <see cref="AccountRole"/> is not an additional role,
        /// a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenAccountRoleNotAdditional_ThrowsModelInvalidException()
        {
            var service = new AdditionalRoleService(_unitOfWork.Object);
            var roleModel = new AdditionalAccountRole(_group, _user, AccountRole.GroupManager);

            try
            {
                service.SaveRole(roleModel);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(AccountRole)));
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
            var service = new AdditionalRoleService(_unitOfWork.Object);

            _accountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>((account) => { savedAccount = account; });

            service.SaveRole(_roleModel);

            _accountRepo.Verify(repo => repo.Save(It.IsAny<Account>()), Times.Once);
            Assert.AreEqual(savedAccount.AdditionalRole, AccountRole.Chairperson);
        }

        /// <summary>
        /// Ensures that the <see cref="AccountRole"/> is not associated to the <see cref="User"/>
        /// if a <see cref="User"/> is not associated.
        /// </summary>
        [TestMethod]
        public void SaveRole_GivenRoleWithNoUser_UnassociatesRole()
        {
            var savedAccount = default(Account);
            var service = new AdditionalRoleService(_unitOfWork.Object);
            _group.Accounts.First().AdditionalRole = AccountRole.Chairperson;

            var roleModel = new AdditionalAccountRole(_group, null, AccountRole.Chairperson);

            _accountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback<Account>((account) => { savedAccount = account; });

            service.SaveRole(roleModel);

            _accountRepo.Verify(repo => repo.Save(It.IsAny<Account>()), Times.Once);
            Assert.IsNull(savedAccount.AdditionalRole);
        }
    }
}
