using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.DeleteUser;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserChecksViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserChecksViewModelBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserChecksViewModelBuilder"/> to test.
        /// </summary>
        private DeleteUserChecksViewModelBuilder _builderToTest;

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
            var deleteUserValidator = new DeleteUserValidator(mockUnitOfWork.Object);
            _builderToTest = new DeleteUserChecksViewModelBuilder(deleteUserValidator);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="DeleteUserValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="DeleteUserRequest"/>, it throws a <see cref="BuilderException"/>.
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
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = _builderToTest
                .SetUser(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="DeleteUserRequest"/>, it builds the <see cref="DeleteUserChecksViewModel"/> using the details from the <see cref="DeleteUserRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingDomainModel_BuildsViewModelUsingDomainModel()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var domainModel = new DeleteUserRequest()
            {
                User = user,
                GlobalRoleCheck = new DeleteUserGlobalRoleRequest()
                {
                    IsDirector = true,
                    IsDeputyDirector = false,
                    IsNationalCoViceChairman = true,
                    IsDgims = false,
                    IsLastiHubPublishingMember = true,
                    User = user
                }
            };
            var viewModel = _builderToTest
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDirector, viewModel.GlobalRoleHolderModel.IsDirector);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDeputyDirector, viewModel.GlobalRoleHolderModel.IsDeputyDirector);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsNationalCoViceChairman, viewModel.GlobalRoleHolderModel.IsNationalCoViceChairman);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDgims, viewModel.GlobalRoleHolderModel.IsDgims);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsLastiHubPublishingMember, viewModel.GlobalRoleHolderModel.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="DeleteUserRequest"/>, it builds the <see cref="DeleteUserChecksViewModel"/> using the <see cref="DeleteUserValidator"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_BuildsViewModelUsingValidator()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var viewModel = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.GlobalRoleHolderModel.IsDirector);
            Assert.IsFalse(viewModel.GlobalRoleHolderModel.IsDeputyDirector);
            Assert.IsFalse(viewModel.GlobalRoleHolderModel.IsNationalCoViceChairman);
            Assert.IsFalse(viewModel.GlobalRoleHolderModel.IsDgims);
            Assert.IsFalse(viewModel.GlobalRoleHolderModel.IsLastiHubPublishingMember);
            Assert.IsTrue(viewModel.GlobalRoleHolderModel.RequiresAction);
            Assert.AreEqual(1, viewModel.GlobalRoleHolderModel.ActionsRequired);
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
