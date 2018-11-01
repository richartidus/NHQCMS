using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserGlobalRoleValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserGlobalRoleValidatorTests
    {
        /// <summary>
        /// Mock unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserGlobalRoleValidator"/> and giving it a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var validator = new DeleteUserGlobalRoleValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDirector(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.Director"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDirector_GivenUserWithoutDirectorRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Director) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDirector(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Director"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDirector_GivenUserWithDirectorRole_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Director) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(validator.IsDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDeputyDirector(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.DeputyDirector"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDeputyDirector_GivenUserWithoutDeputyDirectorRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.DeputyDirector) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDeputyDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDeputyDirector(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.DeputyDirector"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDeputyDirector_GivenUserWithDeputyDirectorRole_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.DeputyDirector) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(validator.IsDeputyDirector(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsNationalCoViceChairman(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsNationalCoViceChairman_GivenUserWithoutNationalCoViceChairmanRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.NationalCoViceChairman) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsNationalCoViceChairman(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsNationalCoViceChairman(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsNationalCoViceChairman_GivenUserWithNationalCoViceChairmanRole_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.NationalCoViceChairman) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(validator.IsNationalCoViceChairman(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDgims(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.Dgims"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsDgims_GivenUserWithoutDgimsRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsDgims(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsDgims(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Dgims"/> role, it returns true.
        /// </summary>
        [TestMethod]
        public void IsDgims_GivenUserWithDgimsRole_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(validator.IsDgims(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that does not have the <see cref="GlobalRole.iHubPublishing"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithoutIHubPublishingRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role but is not the only member of <see cref="GlobalRole.iHubPublishing"/>, it returns false.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithIHubPublishingRole_WithMultipleIHubPublishers_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsFalse(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsLastMemberOfIHubPublishing(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is the only member of <see cref="GlobalRole.iHubPublishing"/>, it returns true.
        /// </summary>
        [TestMethod]
        public void IsLastMemberOfIHubPublishing_GivenUserWithIHubPublishingRole_WithOneIHubPublisher_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> { CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing) });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsTrue(validator.IsLastMemberOfIHubPublishing(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that does have any <see cref="CmsGlobalRole"/>s, it returns true.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithoutAnyRoles_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Director"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDirectorRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(2);
            Assert.IsFalse(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.DeputyDirector"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDeputyDirectorRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(3);
            Assert.IsFalse(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.NationalCoViceChairman"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithNationalCoViceChairmanRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(4);
            Assert.IsFalse(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.Dgims"/> role, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithDgimsRole_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(5);
            Assert.IsFalse(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role but is not the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns true.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithIHubPublishingRole_WithManyIHubPublishers_ReturnsTrue()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing),
                    CmsGlobalRoleModels.GetCmsGlobalRole(7, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(6);
            Assert.IsTrue(validator.IsValid(user));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserGlobalRoleValidator.IsValid(User)"/> and given a <see cref="User"/> that has the <see cref="GlobalRole.iHubPublishing"/> role and is the last member of <see cref="GlobalRole.iHubPublishing"/>, it returns false.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserWithIHubPublishingRole_WithOneIHubPublisher_ReturnsFalse()
        {
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole> {
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(6, GlobalRole.iHubPublishing)
                });
            _mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            var validator = new DeleteUserGlobalRoleValidator(_mockUnitOfWork.Object);
            var user = UserModels.GetValidUserWithAccount(6);
            Assert.IsFalse(validator.IsValid(user));
        }
    }
}
