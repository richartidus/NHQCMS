using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewHeadOfBranchViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewHeadOfBranchViewModerlBuilderTests
    {
        /// <summary>
        /// The mocked <see cref="IUserService"/> to instantiate the <see cref="AssignNewHeadOfBranchViewModelBuilder"/> with.
        /// </summary>
        private Mock<IUserService> _mockUserService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUserService = new Mock<IUserService>();
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewHeadOfBranchViewModelBuilder"/> given a null <see cref="IUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewHeadOfBranchViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewHeadOfBranchViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewHeadOfBranchViewModelBuilder(_mockUserService.Object)
                    .SetBranch(new Branch())
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfBranchViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new AssignNewHeadOfBranchViewModelBuilder(_mockUserService.Object)
                .SetBranch(new Branch())
                .SetUserBeingDeleted(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewHeadOfBranchViewModelBuilder.Build"/>, without setting the <see cref="Branch"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingBranch_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewHeadOfBranchViewModelBuilder(_mockUserService.Object)
                    .SetUserBeingDeleted(UserModels.GetValidUserWithAccount(1))
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_branch", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfBranchViewModelBuilder.Build"/> and setting the <see cref="Branch"/>, it sets the <see cref="Branch"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingBranch_SetsBranch()
        {
            var branch = new Branch()
            {
                Name = "W3C"
            };
            var viewModel = new AssignNewHeadOfBranchViewModelBuilder(_mockUserService.Object)
                .SetUserBeingDeleted(UserModels.GetValidUserWithAccount(1))
                .SetBranch(branch)
                .Build();
            Assert.AreEqual(viewModel.ContextId, branch.Id);
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewHeadOfBranchViewModelBuilder"/>, given all the correct parameters, it returns a built <see cref="AssignNewUserViewModel"/> with the <see cref="SelectList"/> set.
        /// </summary>
        [TestMethod]
        public void Build_GivenAllParameters_BuildsViewModelSelectList()
        {
            var branch = new Branch()
            {
                Name = "W3C"
            };
            var viewModel = new AssignNewHeadOfBranchViewModelBuilder(_mockUserService.Object)
                .SetUserBeingDeleted(UserModels.GetValidUserWithAccount(1))
                .SetBranch(branch)
                .Build();
            Assert.IsNotNull(viewModel.NewUsers);
        }
    }
}
