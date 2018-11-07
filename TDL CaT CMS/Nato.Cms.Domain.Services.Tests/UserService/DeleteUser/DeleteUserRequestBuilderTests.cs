using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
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

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserRequestBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserRequestBuilder _builderToTest;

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
                });
            var mockImsDocumentRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ImsDocument>, ImsDocument>(
                new List<ImsDocument> {
                    DocumentModels.GetValidImsmDocument(1),
                    DocumentModels.GetValidImsmDocument(2),
                    DocumentModels.GetValidImsmDocument(3),
                    DocumentModels.GetValidImsmDocument(4),
                    DocumentModels.GetValidImsmDocument(5)
                });
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            mockUnitOfWork.RegisterMockRepository(mockImsDocumentRepo.Object);
            _mockPermissionChecker = new Mock<IPermissionChecker>();
            _builderToTest = new DeleteUserRequestBuilder(mockUnitOfWork.Object, _mockPermissionChecker.Object);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserRequestBuilder"/> and give it a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(null, _mockPermissionChecker.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserRequestBuilder"/> and give it a null <see cref="IPermissionChecker"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullPermissionChecker_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(UnitOfWorkMocker.MockUnitOfWork().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("permissionChecker", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var deleteUserRequest = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/> and setting the <see cref="User"/>, the <see cref="User"/> gets set.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.AreEqual(user, deleteUserRequest.User);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildsGlobalRoleCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.GlobalRoleCheck);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildsDocumentOriginatorCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.DocumentOriginatorCheck);
        }
    }
}
