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
    /// Tests for the <see cref="Nhqc3sGlobalRoleService"/>.
    /// </summary>
    [TestClass]
    public class Nhqc3sGlobalRoleServiceTests
    {
        /// <summary>
        /// The service to test.
        /// </summary>
        private Nhqc3sGlobalRoleService _serviceToTest;

        /// <summary>
        /// The mock service to test.
        /// </summary>
        private Mock<Nhqc3sGlobalRoleService> _mockServiceToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockNhqc3sGlobalRoleRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nhqc3sGlobalRole>, Nhqc3sGlobalRole>(
                new List<Nhqc3sGlobalRole>
                {
                    Nhqc3sGlobalRoleModels.GetNhqc3sGlobalRole(1, GlobalRole.Director),
                    Nhqc3sGlobalRoleModels.GetNhqc3sGlobalRole(2, GlobalRole.DeputyDirector),
                    Nhqc3sGlobalRoleModels.GetNhqc3sGlobalRole(3, GlobalRole.NationalCoViceChairman),
                    Nhqc3sGlobalRoleModels.GetNhqc3sGlobalRole(4, GlobalRole.Dgims),
                    Nhqc3sGlobalRoleModels.GetNhqc3sGlobalRole(5, GlobalRole.iHubPublishing),
                });
            mockUnitOfWork.RegisterMockRepository(mockNhqc3sGlobalRoleRepo.Object);
            _serviceToTest = new Nhqc3sGlobalRoleService(mockUnitOfWork.Object);
            _mockServiceToTest = new Mock<Nhqc3sGlobalRoleService>(mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the service and given a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new Nhqc3sGlobalRoleService(null);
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
        /// Ensures that when calling AssignNewGlobalRole() given a valid <see cref="User"/>, it assigns the <see cref="Nhqc3sGlobalRole"/> to that <see cref="User"/>.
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
            _mockServiceToTest.Verify(service => service.Save(It.Is<Nhqc3sGlobalRole>(role => role.User == userToAssignRole && role.Role == GlobalRole.iHubPublishing)), Times.Once, "Save was not called with a new iHub publisher.");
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
