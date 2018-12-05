using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewGlobalRoleHolderViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewGlobalRoleHolderViewModelBuilderTests
    {
        /// <summary>
        /// The <see cref="AssignNewGlobalRoleHolderViewModelBuilder"/> to test.
        /// </summary>
        private AssignNewGlobalRoleHolderViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var service = new Mock<IUserService>();
            _builderToTest = new AssignNewGlobalRoleHolderViewModelBuilder(service.Object);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewGlobalRoleHolderViewModelBuilder"/> and give it a null <see cref="IUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewGlobalRoleHolderViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewGlobalRoleHolderViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .SetBuildContext(AssignNewUserContext.NewDirector)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewGlobalRoleHolderViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = _builderToTest
                .SetBuildContext(AssignNewUserContext.NewDirector)
                .SetUserBeingDeleted(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewGlobalRoleHolderViewModelBuilder.Build"/>, and set the <see cref="AssignNewUserContext"/>, it sets the <see cref="AssignNewUserContext"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingBuildContext_SetsBuildContext()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = _builderToTest
                .SetBuildContext(AssignNewUserContext.NewDirector)
                .SetUserBeingDeleted(user)
                .Build();

            Assert.AreEqual(AssignNewUserContext.NewDirector, viewModel.Context);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewGlobalRoleHolderViewModelBuilder.Build"/>, given all the correct parameters, it returns a built <see cref="AssignNewUserViewModel"/> with the <see cref="SelectList"/> built as well.
        /// </summary>
        [TestMethod]
        public void Build_GivenAllParameters_BuildsViewModelSelectList()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = _builderToTest
                .SetBuildContext(AssignNewUserContext.NewDirector)
                .SetUserBeingDeleted(user)
                .Build();

            Assert.IsNotNull(viewModel.NewUsers);
        }
    }
}
