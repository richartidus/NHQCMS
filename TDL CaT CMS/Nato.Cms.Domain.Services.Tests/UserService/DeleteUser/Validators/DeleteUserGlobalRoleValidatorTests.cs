using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleValidatorTests
    {
        /// <summary>
        /// Mock <see cref="ICmsGlobalRoleService"/> for use in tests.
        /// </summary>
        private Mock<ICmsGlobalRoleService> _mockCmsGlobalRoleService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockCmsGlobalRoleService = new Mock<ICmsGlobalRoleService>();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserGlobalRoleValidator"/> and giving it a null <see cref="ICmsGlobalRoleService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullICmsGlobalRoleService_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserGlobalRoleValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("cmsGlobalRoleService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDirector(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.Director"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDirector_GivenUserWithoutDirectorRole_ReturnsFalse()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDirector(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Director"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDirector_GivenUserWithDirectorRole_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.Director)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDeputyDirector(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.DeputyDirector"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDeputyDirector_GivenUserWithoutDeputyDirectorRole_ReturnsFalse()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDeputyDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDeputyDirector(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.DeputyDirector"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDeputyDirector_GivenUserWithDeputyDirectorRole_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.DeputyDirector)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsDeputyDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsNationalCoViceChairman(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsNationalCoViceChairman_GivenUserWithoutNationalCoViceChairmanRole_ReturnsFalse()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsNationalCoViceChairman(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsNationalCoViceChairman(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNationalCoViceChairman_GivenUserWithNationalCoViceChairmanRole_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.NationalCoViceChairman)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsNationalCoViceChairman(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDgims(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.Dgims"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDgims_GivenUserWithoutDgimsRole_ReturnsFalse()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDgims(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDgims(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Dgims"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDgims_GivenUserWithDgimsRole_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.Dgims)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsDgims(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.iHubPublishing"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithoutIHubPublishingRole_ReturnsFalse()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role but is not the only member of <see cref="GlobalRole.iHubPublishing"/>, it returns false.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithIHubPublishingRole_WithMultipleIHubPublishers_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.iHubPublishing),
                CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is the only member of <see cref="GlobalRole.iHubPublishing"/>, it returns true.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithIHubPublishingRole_WithOneIHubPublisher_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.iHubPublishing)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that does have any <see cref="CmsGlobalRole"/>s, it returns true.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithoutAnyRoles_ReturnsTrue()
        {
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Director"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDirectorRole_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.Director)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.DeputyDirector"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDeputyDirectorRole_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.DeputyDirector)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithNationalCoViceChairmanRole_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.NationalCoViceChairman)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Dgims"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDgimsRole_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.Dgims)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role but is not the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns true.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithIHubPublishingRole_WithManyIHubPublishers_ReturnsTrue()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.iHubPublishing),
                CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.CanBeDeleted(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.CanBeDeleted(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithIHubPublishingRole_WithOneIHubPublisher_ReturnsFalse()
        {
            _mockCmsGlobalRoleService.Setup(s => s.GetAll(false)).Returns(new[]
            {
                CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.iHubPublishing)
            }.AsQueryable());
            var validator = new DeleteUserGlobalRoleValidator(_mockCmsGlobalRoleService.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.CanBeDeleted(user));
        }
    }
}
