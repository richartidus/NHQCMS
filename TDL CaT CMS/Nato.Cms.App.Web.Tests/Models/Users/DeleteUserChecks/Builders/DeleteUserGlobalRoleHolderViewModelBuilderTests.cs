using System;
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
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleHolderViewModelBuilderTests
    {
        /// <summary>
        /// A mock <see cref="IDeleteUserGlobalRoleValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserGlobalRoleValidator> _mockValidator;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockValidator = new Mock<IDeleteUserGlobalRoleValidator>();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/> and given a null <see cref="IDeleteUserGlobalRoleValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserGlobalRoleValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserGlobalRoleHolderViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserGlobalRoleValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user and _domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> without setting the <see cref="DeleteUserGlobalRoleRequest"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user and _domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.Director"/>, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDirectorRole_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDirector(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsDirector);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.DeputyDirector"/>, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDeputyDirectorRole_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDeputyDirector(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsDeputyDirector);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.NationalCoViceChairman"/>, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithNationalCoViceChairmanRole_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsNationalCoViceChairman(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsNationalCoViceChairman);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.Dgims"/>, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDgimsRole_ReturnsViewModelWithRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDgims(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsDgims);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.iHubPublishing"/>, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHubPublishingRole_ReturnsViewModelWithRequiredActions()
        {

            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsLastMemberOfIHubPublishing(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsLastiHubPublishingMember);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with multiple <see cref="GlobalRole"/>s, it returns a built <see cref="DeleteUserGlobalRoleHolderViewModel"/> with an action required for each <see cref="GlobalRole"/> that the <see cref="User"/> has.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithManyRoles_ReturnsViewModelWithRequiredActionsPerRole()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDirector(user)).Returns(true);
            _mockValidator.Setup(v => v.IsDeputyDirector(user)).Returns(true);
            _mockValidator.Setup(v => v.IsNationalCoViceChairman(user)).Returns(true);
            _mockValidator.Setup(v => v.IsDgims(user)).Returns(true);
            _mockValidator.Setup(v => v.IsLastMemberOfIHubPublishing(user)).Returns(true);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsDirector);
            Assert.IsTrue(viewModel.IsDeputyDirector);
            Assert.IsTrue(viewModel.IsNationalCoViceChairman);
            Assert.IsTrue(viewModel.IsDgims);
            Assert.IsTrue(viewModel.IsLastiHubPublishingMember);
            Assert.AreEqual(5, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="DeleteUserGlobalRoleRequest"/>, it uses the details from the <see cref="DeleteUserGlobalRoleRequest"/> to build the <see cref="DeleteUserGlobalRoleHolderViewModel"/> rather than the <see cref="DeleteUserGlobalRoleValidator"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenDomainModel_BuildsViewModelUsingDomainModel()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var domainModel = DeleteUserModels.GetGlobalRoleRequest();

            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.IsDirector, viewModel.IsDirector);
            Assert.AreEqual(domainModel.IsDeputyDirector, viewModel.IsDeputyDirector);
            Assert.AreEqual(domainModel.IsNationalCoViceChairman, viewModel.IsNationalCoViceChairman);
            Assert.AreEqual(domainModel.IsDgims, viewModel.IsDgims);
            Assert.AreEqual(domainModel.IsLastiHubPublishingMember, viewModel.IsLastiHubPublishingMember);
            Assert.AreEqual(domainModel.User.Id,  viewModel.UserId);
        }

        /// <summary>
        /// Instantiates and returns the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/>.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/>.</returns>
        private DeleteUserGlobalRoleHolderViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserGlobalRoleHolderViewModelBuilder(_mockValidator.Object);
        }
    }
}
