using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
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
        /// Mock permission checker for use in tests.
        /// </summary>
        private Mock<IPermissionChecker> _mockPermissionChecker;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            var mockImsDocumentRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ImsDocument>, ImsDocument>(
                new List<ImsDocument> {
                    DocumentModels.GetValidImsmDocument(1),
                    DocumentModels.GetValidImsmDocument(2),
                    DocumentModels.GetValidImsmDocument(3),
                    DocumentModels.GetValidImsmDocument(4),
                    DocumentModels.GetValidImsmDocument(5)
                });
            mockUnitOfWork.RegisterMockRepository(mockImsDocumentRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            _mockPermissionChecker = new Mock<IPermissionChecker>();
            var deleteUserValidator = new DeleteUserValidator(mockUnitOfWork.Object, _mockPermissionChecker.Object);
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
                },
                DocumentOriginatorCheck = new DeleteUserDocumentOriginatorRequest()
                {
                    OriginatorsDocuments = new List<ImsDocument>()
                    {
                        DocumentModels.GetValidImsmDocument(1),
                        DocumentModels.GetValidImsmDocument(2),
                        DocumentModels.GetValidImsmDocument(3)
                    },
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
            Assert.IsNotNull(viewModel.DocumentOriginatorCheckModel);
            Assert.AreEqual(user.Id, viewModel.DocumentOriginatorCheckModel.UserId);
            Assert.AreEqual(0, viewModel.DocumentOriginatorCheckModel.ActionsRequired);
        }
    }
}
