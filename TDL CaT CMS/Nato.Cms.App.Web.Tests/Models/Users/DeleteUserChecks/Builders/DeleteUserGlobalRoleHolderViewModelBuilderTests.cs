using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleHolderViewModelBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserGlobalRoleHolderViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    GetMockRole(2, GlobalRole.Director),
                    GetMockRole(3, GlobalRole.DeputyDirector),
                    GetMockRole(4, GlobalRole.NationalCoViceChairman),
                    GetMockRole(5, GlobalRole.Dgims),
                    GetMockRole(6, GlobalRole.iHubPublishing),
                    GetMockRole(7, GlobalRole.iHubPublishing)
                });
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var globalRoleValidator = new DeleteUserGlobalRoleValidator(mockUnitOfWork.Object);
            _builderToTest = new DeleteUserGlobalRoleHolderViewModelBuilder(globalRoleValidator);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/> and given a null <see cref="DeleteUserGlobalRoleValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullValidator_ThrowsArgumentNullException()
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
                var viewModel = _builderToTest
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
                var viewModel = _builderToTest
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
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = _builderToTest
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
            var user = UserModels.GetValidUserWithAccount(3);
            var viewModel = _builderToTest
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
            var user = UserModels.GetValidUserWithAccount(4);
            var viewModel = _builderToTest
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
            var user = UserModels.GetValidUserWithAccount(5);
            var viewModel = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.RequiresAction);
            Assert.IsTrue(viewModel.IsDgims);
            Assert.AreEqual(1, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.iHubPublishing"/> where the <see cref="User"/> is not the only member, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> without actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHubPublishingRole_WithManyIHubPublishers_ReturnsViewModelWithoutRequiredActions()
        {
            var user = UserModels.GetValidUserWithAccount(6);
            var viewModel = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(viewModel.RequiresAction);
            Assert.IsFalse(viewModel.IsLastiHubPublishingMember);
            Assert.AreEqual(0, viewModel.ActionsRequired);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleHolderViewModelBuilder.Build"/> given a <see cref="User"/> with the role of <see cref="GlobalRole.iHubPublishing"/> where the <see cref="User"/> is the only member, it returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with actions required.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHubPublishingRole_WithOneIHubPublisher_ReturnsViewModelWithRequiredActions()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    GetMockRole(2, GlobalRole.Director),
                    GetMockRole(3, GlobalRole.DeputyDirector),
                    GetMockRole(4, GlobalRole.NationalCoViceChairman),
                    GetMockRole(5, GlobalRole.Dgims),
                    GetMockRole(6, GlobalRole.iHubPublishing)
                });
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var globalRoleValidator = new DeleteUserGlobalRoleValidator(mockUnitOfWork.Object);
            var builderToTest = new DeleteUserGlobalRoleHolderViewModelBuilder(globalRoleValidator);

            var user = UserModels.GetValidUserWithAccount(6);
            var viewModel = builderToTest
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
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    GetMockRole(2, GlobalRole.Director),
                    GetMockRole(2, GlobalRole.DeputyDirector),
                    GetMockRole(2, GlobalRole.NationalCoViceChairman),
                    GetMockRole(2, GlobalRole.Dgims),
                    GetMockRole(2, GlobalRole.iHubPublishing)
                });
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var globalRoleValidator = new DeleteUserGlobalRoleValidator(mockUnitOfWork.Object);
            var builderToTest = new DeleteUserGlobalRoleHolderViewModelBuilder(globalRoleValidator);

            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = builderToTest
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
            var domainModel = new DeleteUserGlobalRoleRequest()
            {
                IsDirector = true,
                IsDeputyDirector = false,
                IsNationalCoViceChairman = true,
                IsDgims = false,
                IsLastiHubPublishingMember = true,
                User = user
            };

            var viewModel = _builderToTest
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
        /// Gets a mock <see cref="CmsGlobalRole"/> for use in tests.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to set to the <see cref="CmsGlobalRole"/>.</param>
        /// <param name="role">The <see cref="GlobalRole"/> to set.</param>
        /// <returns>A mock <see cref="CmsGlobalRole"/>.</returns>
        private CmsGlobalRole GetMockRole(int userId, GlobalRole role)
        {
            return new CmsGlobalRole()
            {
                UserId = userId,
                Role = role
            };
        }
    }
}
