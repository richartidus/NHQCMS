using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserLastHeadOfDelegationViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDeleteUserService"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserService> _mockDeleteUserService;

        /// <summary>
        /// Mock <see cref="IGroupService"/> for use in tests.
        /// </summary>
        private Mock<IGroupService> _mockGroupService;


        /// <summary>
        /// Mock <see cref="IAccountService"/> for use in tests.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// Mock <see cref="IDeleteUserLastHeadOfDelegationValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastHeadOfDelegationValidator> _mockLastHeadOfDelegationValidator;

        /// <summary>
        /// The last head of delegation of all the <see cref="Group"/>(s) for use in tests.
        /// </summary>
        private User _lastHeadOfDelegation;

        /// <summary>
        /// User that is not the last head of delegation of any <see cref="Group"/> for the use in tests.
        /// </summary>
        private User _notLastHeadOfDelegation;

        /// <summary>
        /// The <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserLastHeadOfDelegationViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockLastHeadOfDelegationValidator = new Mock<IDeleteUserLastHeadOfDelegationValidator>();
            _mockDeleteUserService = new Mock<IDeleteUserService>();
            _mockGroupService = new Mock<IGroupService>();
            _mockAccountService = new Mock<IAccountService>();
            _lastHeadOfDelegation = UserModels.GetValidUser(2);
            _notLastHeadOfDelegation = UserModels.GetValidUser(3);
            var emptyGroupObject = new List<Group>();
            var groups = new List<Group>();
            for (int i = 0; i < 3; i++)
            {
                var group = new Group("group" + i)
                {
                    Accounts = new List<Account>()
                };
                var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.HeadOfDelegation, _lastHeadOfDelegation.Id);
                _lastHeadOfDelegation.Accounts.Add(account);
                groups.Add(group);
            }

            _mockAccountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_lastHeadOfDelegation, AccountRole.HeadOfDelegation)).Returns(groups.AsQueryable());
            _mockAccountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_notLastHeadOfDelegation, AccountRole.HeadOfDelegation)).Returns(emptyGroupObject.AsQueryable());
            _mockGroupService.Setup(s => s.GetAll(true)).Returns(groups.AsQueryable());
            _builderToTest = new DeleteUserLastHeadOfDelegationViewModelBuilder(_mockLastHeadOfDelegationValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> and giving it null <see cref="IDeleteUserLastGroupManagerValidator"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserLastGroupManagerValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastHeadOfDelegationViewModelBuilder(null, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("validator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> and giving it null <see cref="IGroupService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastHeadOfDelegationViewModelBuilder(_mockLastHeadOfDelegationValidator.Object, _mockDeleteUserService.Object, null, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> and giving it null <see cref="IDeleteUserService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastHeadOfDelegationViewModelBuilder(_mockLastHeadOfDelegationValidator.Object, null, _mockGroupService.Object, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> and giving it null <see cref="IAccountService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastHeadOfDelegationViewModelBuilder(_mockLastHeadOfDelegationValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder.Build"/> without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var builder = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder.Build"/>, given a <see cref="User"/> that is last <see cref="AccountRole.HeadOfDelegation"/>, it returns the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsLastHoD_ReturnsViewModelWithRequiredActions()
        {
            var viewModel = _builderToTest
                .SetUser(_lastHeadOfDelegation)
                .Build();
            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups);
            Assert.AreEqual(viewModel.Groups.Count(), 3);
            Assert.IsTrue(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder.Build"/>, given a <see cref="User"/> that is not last <see cref="AccountRole.HeadOfDelegation"/>, it returns the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> without actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsNotLastHeadOfDelegation_ReturnsViewModelWithoutRequiredActions()
        {
            var viewModel = GetInstantiatedBuilder()
                .SetUser(_notLastHeadOfDelegation)
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups.Count());
            Assert.AreEqual(0, viewModel.Groups.Count());
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserLastHeadOfDelegationRequest"/>, it returns the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidViewModel_ReturnsViewModelWithoutRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetLastHeadOfDelegationRequest(true))
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups.Count());
            Assert.AreEqual(viewModel.Groups.Count(), 0);
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder.Build"/>, given an invalid <see cref="DeleteUserLastHeadOfDelegationRequest"/>, it returns the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidViewModel_ReturnsViewModelWithRequiredActions()
        {
            var viewModel = GetInstantiatedBuilder()
                .SetUser(_notLastHeadOfDelegation)
                .SetDomainModel(DeleteUserModels.GetLastHeadOfDelegationRequest(false))
                .Build();
            Assert.AreEqual(1, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups.Count());
            Assert.AreEqual(viewModel.Groups.Count(), 1);
            Assert.IsTrue(viewModel.RequiresAction);
        }

        /// <summary>
        /// Instantiates and returns the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserHeadOfBranchViewModelBuilder"/>.</returns>
        private DeleteUserLastHeadOfDelegationViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserLastHeadOfDelegationViewModelBuilder(_mockLastHeadOfDelegationValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
        }
    }
}
