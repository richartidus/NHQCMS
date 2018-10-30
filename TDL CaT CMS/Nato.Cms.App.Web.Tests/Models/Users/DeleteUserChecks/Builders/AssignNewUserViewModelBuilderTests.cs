using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewUserViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewUserViewModelBuilderTests
    {
        /// <summary>
        /// The <see cref="AssignNewUserViewModelBuilder"/> to test.
        /// </summary>
        private AssignNewUserViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockUserRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User> {
                    UserModels.GetValidUserWithAccount(1),
                    UserModels.GetValidUserWithAccount(2),
                    UserModels.GetValidUserWithAccount(3),
                    UserModels.GetValidUserWithAccount(4),
                    UserModels.GetValidUserWithAccount(5)
                });
            var mockSupportStaffRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<SupportStaff>, SupportStaff>(
                new List<SupportStaff> {
                    new SupportStaff("Test1", "TE1", 1),
                    new SupportStaff("Test2", "TE2", 2),
                    new SupportStaff("Test3", "TE3", 3)
                });
            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockSupportStaffRepo.Object);
            _builderToTest = new AssignNewUserViewModelBuilder(mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="AssignNewUserViewModelBuilder"/> and give it a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new AssignNewUserViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewUserViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when you call <see cref="AssignNewUserViewModelBuilder.Build"/>, without setting the <see cref="AssignNewUserContext"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingBuildContext_ThrowsBuilderException()
        {
            try
            {
                var user = UserModels.GetValidUserWithAccount(1);
                var viewModel = _builderToTest
                    .SetUserBeingDeleted(user)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_context", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewUserViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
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
        /// Ensures that when you call <see cref="AssignNewUserViewModelBuilder.Build"/>, and set the <see cref="AssignNewUserContext"/>, it sets the <see cref="AssignNewUserContext"/> in the <see cref="AssignNewUserViewModel"/>.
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
        /// Ensures that when you call <see cref="AssignNewUserViewModelBuilder.Build"/>, given all the correct parameters, it returns a built <see cref="AssignNewUserViewModel"/> with the <see cref="SelectList"/> built as well.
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
