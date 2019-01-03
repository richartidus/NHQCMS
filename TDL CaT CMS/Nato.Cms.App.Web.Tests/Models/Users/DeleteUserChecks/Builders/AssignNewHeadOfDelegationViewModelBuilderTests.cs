using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewHeadOfDelegationViewModelBuilderTests
    {
        /// <summary>
        /// Mocked <see cref="IUserService"/> to instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> with.
        /// </summary>
        private Mock<IUserService> _mockUserService;

        /// <summary>
        /// Mocked <see cref="IAccountService"/> to instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> with.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUserService = new Mock<IUserService>();
            _mockAccountService = new Mock<IAccountService>();
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> given null <see cref="IUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewHeadOfDelegationViewModelBuilder(null, _mockAccountService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> given null <see cref="IAccountService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewHeadOfDelegationViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, _mockAccountService.Object)
                    .SetGroup(GroupModels.GetValidGroup())
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfDelegationViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, _mockAccountService.Object)
                .SetGroup(GroupModels.GetValidGroup())
                .SetUserBeingDeleted(user)
                .Build();
            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfDelegationViewModelBuilder.Build"/> without setting the <see cref="Group"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingGroup_ThrowsBuilderException()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            try
            {
                var viewModel = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, _mockAccountService.Object)
                    .SetUserBeingDeleted(user)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_group", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfDelegationViewModelBuilder.Build"/> and setting the <see cref="Group"/>, it sets the <see cref="Group"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingGroup_SetsGroup()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var group = GroupModels.GetValidGroup();
            var viewModel = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, _mockAccountService.Object)
                .SetGroup(group)
                .SetUserBeingDeleted(user)
                .Build();
            Assert.AreEqual(group.Id, viewModel.ContextId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfDelegationViewModelBuilder.Build"/>, given all correct parameters, it returns a built <see cref="AssignNewUserViewModel"/> with the <see cref="SelectList"/> set.
        /// </summary>
        [TestMethod]
        public void Build_GivenAllParameters_BuildsViewModelSelectList()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var group = GroupModels.GetValidGroup();
            var viewModel = new AssignNewHeadOfDelegationViewModelBuilder(_mockUserService.Object, _mockAccountService.Object)
                .SetGroup(group)
                .SetUserBeingDeleted(user)
                .Build();
            Assert.IsNotNull(viewModel.NewUsers);
        }
    }
}