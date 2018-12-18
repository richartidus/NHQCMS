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
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserLastGroupManagerViewModelBuilderTests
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
        /// Mock <see cref="IDeleteUserLastGroupManagerValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastGroupManagerValidator> _mockLastGroupManagerValidator;

        /// <summary>
        /// The last group manager of all the <see cref="Group"/>(s) for use in tests.
        /// </summary>
        private User _lastGroupManager;

        /// <summary>
        /// The user that is not the last group manager of any of the <see cref="Group"/>(s) for use in tests.
        /// </summary>
        private User _notLastGroupManager;

        /// <summary>
        /// The <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserLastGroupManagerViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockLastGroupManagerValidator = new Mock<IDeleteUserLastGroupManagerValidator>();
            _mockDeleteUserService = new Mock<IDeleteUserService>();
            _mockGroupService = new Mock<IGroupService>();
            _mockAccountService = new Mock<IAccountService>();
            _lastGroupManager = UserModels.GetValidUser(2);
            _notLastGroupManager = UserModels.GetValidUser(3);
            var emptyGroupObject = new List<Group>();
            var groups = new List<Group>();
            for (int i = 0; i < 3; i++)
            {
                var group = new Group("group" + i)
                {
                    Accounts = new List<Account>()
                };
                var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.GroupManager, _lastGroupManager.Id);
                _lastGroupManager.Accounts.Add(account);
                groups.Add(group);
            }

            _mockAccountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_lastGroupManager, AccountRole.GroupManager)).Returns(groups.AsQueryable());
            _mockAccountService.Setup(s => s.GetGroupsWithLastInRoleForUser(_notLastGroupManager, AccountRole.GroupManager)).Returns(emptyGroupObject.AsQueryable());
            _mockGroupService.Setup(s => s.GetAll(true)).Returns(groups.AsQueryable());
            _builderToTest = new DeleteUserLastGroupManagerViewModelBuilder(_mockLastGroupManagerValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> and giving it null <see cref="IDeleteUserLastGroupManagerValidator"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserLastGroupManagerValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerViewModelBuilder(null, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("validator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> and giving it null <see cref="IGroupService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerViewModelBuilder(_mockLastGroupManagerValidator.Object, _mockDeleteUserService.Object, null, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> and giving it null <see cref="IDeleteUserService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerViewModelBuilder(_mockLastGroupManagerValidator.Object, null, _mockGroupService.Object, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> and giving it null <see cref="IAccountService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserLastGroupManagerViewModelBuilder(_mockLastGroupManagerValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserLastGroupManagerViewModelBuilder.Build"/> without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a <see cref="User"/> that is a <see cref="Branch.BranchHead"/>, it returns the <see cref="DeleteUserHeadOfBranchViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsLastGroupManager_ReturnsViewModelWithRequiredActions()
        {
            var viewModel = _builderToTest
                .SetUser(_lastGroupManager)
                .Build();
            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups);
            Assert.AreEqual(viewModel.Groups.Count(), 3);
            Assert.IsTrue(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a <see cref="User"/> that is not a <see cref="Branch.BranchHead"/>, it returns the <see cref="DeleteUserHeadOfBranchViewModel"/> without actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsNotLastGroupManager_ReturnsViewModelWithoutRequiredActions()
        {
            var viewModel = GetInstantiatedBuilder()
                .SetUser( _notLastGroupManager)
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups.Count());
            Assert.AreEqual(0, viewModel.Groups.Count());
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserHeadOfBranchRequest"/>, it returns the <see cref="DeleteUserHeadOfBranchItemViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidViewModel_ReturnsViewModelWithoutRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetLastGroupManagerRequest(true))
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.IsNotNull(viewModel.Groups.Count());
            Assert.AreEqual(viewModel.Groups.Count(), 0);
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given an invalid <see cref="DeleteUserHeadOfBranchRequest"/>, it returns the <see cref="DeleteUserHeadOfBranchItemViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidViewModel_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetLastGroupManagerRequest(false))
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
        private DeleteUserLastGroupManagerViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserLastGroupManagerViewModelBuilder(_mockLastGroupManagerValidator.Object, _mockDeleteUserService.Object, _mockGroupService.Object, _mockAccountService.Object);
        }
    }
}
