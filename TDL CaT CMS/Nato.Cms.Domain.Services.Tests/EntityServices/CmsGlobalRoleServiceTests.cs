using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="CmsGlobalRoleService"/>.
    /// </summary>
    [TestClass]
    public class CmsGlobalRoleServiceTests
    {
        /// <summary>
        /// The service to test.
        /// </summary>
        private CmsGlobalRoleService _serviceToTest;

        /// <summary>
        /// The mock service to test.
        /// </summary>
        private Mock<CmsGlobalRoleService> _mockServiceToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockCmsGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<CmsGlobalRole>, CmsGlobalRole>(
                new List<CmsGlobalRole>
                {
                    CmsGlobalRoleModels.GetCmsGlobalRole(1, GlobalRole.Director),
                    CmsGlobalRoleModels.GetCmsGlobalRole(2, GlobalRole.DeputyDirector),
                    CmsGlobalRoleModels.GetCmsGlobalRole(3, GlobalRole.NationalCoViceChairman),
                    CmsGlobalRoleModels.GetCmsGlobalRole(4, GlobalRole.Dgims),
                    CmsGlobalRoleModels.GetCmsGlobalRole(5, GlobalRole.iHubPublishing),
                });
            mockUnitOfWork.RegisterMockRepository(mockCmsGlobalRoleRepo.Object);
            _serviceToTest = new CmsGlobalRoleService(mockUnitOfWork.Object);
            _mockServiceToTest = new Mock<CmsGlobalRoleService>(mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the service and given a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new CmsGlobalRoleService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call AssignNewGlboalRole() and give it a <see cref="User"/> that is not support staff, it throws an <see cref="InvalidUserAssignedException"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewGlobalRole_GivenUserThatIsNotSupportStaff_ThrowsInvalidUserAssignedException()
        {
            try
            {
                _serviceToTest.AssignNewGlobalRole(UserModels.GetValidUser(), GlobalRole.Director);
                Assert.Fail($"{nameof(InvalidUserAssignedException)} was not thrown");
            }
            catch (InvalidUserAssignedException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling AssignNewGlobalRole() given a valid <see cref="User"/>, it assigns the <see cref="CmsGlobalRole"/> to that <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewGlobalRole_GivenValidUser_AssignsRoleToGivenUser()
        {
            var userToAssignRole = UserModels.GetValidSupportStaffUser(15);
            _serviceToTest.AssignNewGlobalRole(userToAssignRole, GlobalRole.Director);
            var directorRole = _serviceToTest.GetAll()
                .Single(role => role.Role == GlobalRole.Director);
            Assert.AreEqual(userToAssignRole, directorRole.User);
        }

        /// <summary>
        /// Ensures that when calling AssignNewGlobalRole() given the role of IHubPublishing and setting newIHubPublisher to true, it creates a new IHubPublisher.
        /// </summary>
        [TestMethod]
        public void AssignNewGlobalRole_NewIHubPublisher_CreatesNewIHubPublisher()
        {
            var userToAssignRole = UserModels.GetValidSupportStaffUser(15);
            _mockServiceToTest.Object.AssignNewGlobalRole(userToAssignRole, GlobalRole.iHubPublishing);
            _mockServiceToTest.Verify(service => service.Save(It.Is<CmsGlobalRole>(role => role.User == userToAssignRole && role.Role == GlobalRole.iHubPublishing)), Times.Once, "Save was not called with a new iHub publisher.");
        }

        /// <summary>
        /// Ensures that when calling AssignNewGlobalRole() given the role of IHubPublishing and setting newIHubPublisher to false, it replaces the existing iHub Publisher (In cases of where there's only 1 iHub publisher).
        /// </summary>
        [TestMethod]
        public void AssignNewGlobalRole_ExistingIHubPublisher_AssignsIHubPublishingToGivenUser()
        {
            var userToAssignRole = UserModels.GetValidSupportStaffUser(15);
            _serviceToTest.AssignNewGlobalRole(userToAssignRole, GlobalRole.iHubPublishing, false);
            var directorRole = _serviceToTest.GetAll()
                .Single(role => role.Role == GlobalRole.iHubPublishing);
            Assert.AreEqual(userToAssignRole, directorRole.User);
        }

    }
}
