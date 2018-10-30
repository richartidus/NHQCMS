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
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleRequestBuilderTests
    {
        /// <summary>
        /// <see cref="DeleteUserGlobalRoleValidator"/> for use in tests.
        /// </summary>
        private DeleteUserGlobalRoleValidator _globalRoleValidator;

        /// <summary>
        /// <see cref="Mock{T}"/> <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// The <see cref="DeleteUserGlobalRoleRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserGlobalRoleRequestBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    GetMockRole(2, GlobalRole.Director),
                    GetMockRole(3, GlobalRole.DeputyDirector),
                    GetMockRole(4, GlobalRole.NationalCoViceChairman),
                    GetMockRole(5, GlobalRole.Dgims),
                    GetMockRole(6, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            _globalRoleValidator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            _builderToTest = new DeleteUserGlobalRoleRequestBuilder(_globalRoleValidator);
        }

        /// <summary>
        /// Ensures that when instantiating the builder and giving it a null <see cref="DeleteUserGlobalRoleValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullValidator_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserGlobalRoleRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("validator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var request = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.Director"/> role, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDirectorRole_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(2);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsTrue(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.DeputyDirector"/> role, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDeputyDirectorRole_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(3);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsTrue(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithNationalCoViceChairmanRole_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(4);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsTrue(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.Dgims"/> role, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithDgimsRole_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(5);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsTrue(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHupPublisherRole_WithOneIHubPublisher_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(6);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsFalse(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsTrue(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is not the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns a valid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHupPublisherRole_WithManyIHubPublisher_ReturnsValidRequest()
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
            var builderToTest = new DeleteUserGlobalRoleRequestBuilder(globalRoleValidator);

            var user = UserModels.GetValidUserWithAccount(6);
            var request = builderToTest
                .SetUser(user)
                .Build();

            Assert.IsTrue(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has no <see cref="CmsGlobalRole"/>, it returns a valid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithoutAnyRoles_ReturnsValidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var request = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsTrue(request.IsValid);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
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
