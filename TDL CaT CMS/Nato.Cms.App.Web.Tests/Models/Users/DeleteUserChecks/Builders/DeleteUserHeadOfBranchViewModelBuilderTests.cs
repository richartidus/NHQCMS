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
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserHeadOfBranchViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDeleteUserService"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserService> _mockDeleteUserService;

        /// <summary>
        /// Mock <see cref="IBranchService"/> for use in tests.
        /// </summary>
        private Mock<IBranchService> _mockBranchService;

        /// <summary>
        /// Mock <see cref="IDeleteUserHeadOfBranchValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserHeadOfBranchValidator> _mockHeadOfBranchValidator;

        /// <summary>
        /// The <see cref="Branch.BranchHead"/> of all the <see cref="Branch"/>(s) for use in tests.
        /// </summary>
        private User _headOfBranch;

        /// <summary>
        /// The <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserHeadOfBranchViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockHeadOfBranchValidator = new Mock<IDeleteUserHeadOfBranchValidator>();
            _mockDeleteUserService = new Mock<IDeleteUserService>();
            _mockBranchService = new Mock<IBranchService>();
            var user = UserModels.GetValidUserWithAccount(1);

        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> and giving it null <see cref="IDeleteUserHeadOfBranchValidator"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserHeadOfBranchValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserHeadOfBranchViewModelBuilder(null, _mockDeleteUserService.Object, _mockBranchService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("validator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> and giving it null <see cref="IBranchService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullBranchService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserHeadOfBranchViewModelBuilder(_mockHeadOfBranchValidator.Object, _mockDeleteUserService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("branchService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> and giving it null <see cref="IDeleteUserService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUserService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserHeadOfBranchViewModelBuilder(_mockHeadOfBranchValidator.Object, null, _mockBranchService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/> without setting the <see cref="User"/> it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var builder = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/> without setting the <see cref="DeleteUserHeadOfBranchRequest"/> it throws a <see cref="BuilderException"/>
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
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
        public void Build_GivenUserWithThatIsHeadOfBranch_ReturnsViewModelWithRequiredActions()
        {
            _headOfBranch = UserModels.GetValidUserWithAccount(2);
            var branches = new List<Branch>();
            for (int i = 0; i < 3; i++)
            {
                var branch = new Branch()
                {
                    Name = "TestBranch" + i,
                    BranchHead = _headOfBranch
                };
                branches.Add(branch);
            }

            _mockBranchService.Setup(s => s.GetAll(true)).Returns(branches.AsQueryable());
            _builderToTest = new DeleteUserHeadOfBranchViewModelBuilder(_mockHeadOfBranchValidator.Object, _mockDeleteUserService.Object, _mockBranchService.Object);
            var viewModel = _builderToTest
                .SetUser(_headOfBranch)
                .Build();
            Assert.AreEqual(3, viewModel.ActionsRequired);
            Assert.AreEqual(_headOfBranch.Id, viewModel.UserId);
            Assert.IsNotNull(viewModel.Branches);
            Assert.AreEqual(viewModel.Branches.Count(), 3);
            Assert.IsTrue(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a <see cref="User"/> that is not a <see cref="Branch.BranchHead"/>, it returns the <see cref="DeleteUserHeadOfBranchViewModel"/> without actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithThatIsNotHeadOfBranch_ReturnsViewModelWithoutRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.IsNotNull(viewModel.Branches.Count());
            Assert.AreEqual(viewModel.Branches.Count(), 0);
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserHeadOfBranchRequest"/>, it returns the <see cref="DeleteUserHeadOfBranchItemViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidViewModel_ReturnsViewModelWithoutRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetHeadOfBranchRequest(true))
                .Build();
            Assert.AreEqual(0, viewModel.ActionsRequired);
            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.IsNotNull(viewModel.Branches.Count());
            Assert.AreEqual(viewModel.Branches.Count(), 0);
            Assert.IsFalse(viewModel.RequiresAction);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchViewModelBuilder.Build"/>, given a valid <see cref="DeleteUserHeadOfBranchRequest"/>, it returns the <see cref="DeleteUserHeadOfBranchItemViewModel"/> with no actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidViewModel_ReturnsViewModelWitRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(DeleteUserModels.GetHeadOfBranchRequest(false))
                .Build();
            Assert.AreEqual(1, viewModel.ActionsRequired);
            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.IsNotNull(viewModel.Branches.Count());
            Assert.AreEqual(viewModel.Branches.Count(), 1);
            Assert.IsTrue(viewModel.RequiresAction);
        }

        /// <summary>
        /// Instantiates and returns the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserHeadOfBranchViewModelBuilder"/>.</returns>
        private DeleteUserHeadOfBranchViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserHeadOfBranchViewModelBuilder(_mockHeadOfBranchValidator.Object, _mockDeleteUserService.Object, _mockBranchService.Object);
        }
    }
}
