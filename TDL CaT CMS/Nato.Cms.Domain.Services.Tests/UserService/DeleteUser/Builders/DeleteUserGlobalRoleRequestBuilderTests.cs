using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleRequestBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserGlobalRoleRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserGlobalRoleRequestBuilder _builderToTest;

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
            _builderToTest = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object);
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
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDirector(user)).Returns(true);
            var request = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object)
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsFalse(request.CanBeDeleted);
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
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDeputyDirector(user)).Returns(true);
            var request = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object)
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsFalse(request.CanBeDeleted);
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
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsNationalCoViceChairman(user)).Returns(true);
            var request = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object)
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsFalse(request.CanBeDeleted);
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
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsDgims(user)).Returns(true);
            var request = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object)
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsFalse(request.CanBeDeleted);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsTrue(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role, it returns an invalid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithIHupPublisherRole_ReturnsInvalidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            _mockValidator.Setup(v => v.IsLastMemberOfIHubPublishing(user)).Returns(true);
            var request = new DeleteUserGlobalRoleRequestBuilder(_mockValidator.Object)
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsFalse(request.CanBeDeleted);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsTrue(request.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleRequestBuilder.Build"/> given a <see cref="User"/> that has no <see cref="Nhqc3sGlobalRole"/>, it returns a valid <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserWithoutAnyRoles_ReturnsValidRequest()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var request = _builderToTest
                .SetUser(user)
                .Build()
                as DeleteUserGlobalRoleRequest;

            Assert.IsTrue(request.CanBeDeleted);
            Assert.IsFalse(request.IsDirector);
            Assert.IsFalse(request.IsDeputyDirector);
            Assert.IsFalse(request.IsNationalCoViceChairman);
            Assert.IsFalse(request.IsDgims);
            Assert.IsFalse(request.IsLastiHubPublishingMember);
        }
    }
}
