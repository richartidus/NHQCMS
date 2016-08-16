using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.Exceptions;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceServiceTests"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceServiceTests
    {
        /// <summary>
        /// Mock Unit Of Work for testing interaction with the database.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Repository containing the <see cref="MilitaryService"/> entities within the <see cref="UnitOfWork"/>.
        /// </summary>
        private Mock<GenericRepository<MilitaryService>> _mockMilitaryServiceRepo;

        /// <summary>
        /// Constructs the enviornment for testing.
        /// </summary>
        [TestInitialize]
        public void TestIntiatilize()
        {
            var militaryServices = new List<MilitaryService>
            {
                new MilitaryService("Test Service A", "TE", 1),
                new MilitaryService("Test Service B", "PO", 2),
                new MilitaryService("Test Service C", "HI", 3)
            };
            _mockMilitaryServiceRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<MilitaryService>, MilitaryService>(militaryServices);
            _mockUnitOfWork
                .Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>())
                .Returns(_mockMilitaryServiceRepo.Object);
        }

        /// <summary>
        /// Test that saving with an incorrect abbreviation within the model state
        /// throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void SaveMilitaryService_GivenAbbreviationThatExists_ThrowsModelStateException()
        {
            var militaryServiceToSave = new MilitaryServiceViewModel { Id = 1, Name = "Test Service", Abbreviation = "PO" };
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);
            try
            {
                service.Save(militaryServiceToSave.ToDomainModel());
                Assert.Fail("Invalid Model Exception not thrown.");
            }
            catch (ModelInvalidException ex)
            {
                Assert.IsTrue(ex.ModelErrors.Any(error => error.Key == nameof(militaryServiceToSave.Abbreviation)));
            }
        }

        /// <summary>
        /// Test that saving with an incorrect name within the model state
        /// throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void SaveMilitaryService_GivenNameThatExists_ThrowsModelStateException()
        {
            var militaryServiceToSave = new MilitaryServiceViewModel { Id = 1, Abbreviation = "BL", Name = "Test Service B" };
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);
            try
            {
                service.Save(militaryServiceToSave.ToDomainModel());
                Assert.Fail("Invalid Model Exception not thrown.");
            }
            catch (ModelInvalidException ex)
            {
                Assert.IsTrue(ex.ModelErrors.Any(error => error.Key == nameof(militaryServiceToSave.Name)));
            }
        }

        /// <summary>
        /// Test that using the service to save saves a domain model with the correct properties.
        /// </summary>
        [TestMethod]
        public void SaveMilitaryService_GivenService_ServiceContainsProperty()
        {
            var savedMilitaryService = default(MilitaryService);
            var militaryServiceToSave = new MilitaryServiceViewModel { Id = 5, Name = "Test Service", Abbreviation = "TE" };
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);
            _mockUnitOfWork
                .Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>().Save(It.IsAny<MilitaryService>()))
                .Callback<MilitaryService>((mService) => savedMilitaryService = mService);

            service.Save(militaryServiceToSave.ToDomainModel());

            Assert.AreEqual(savedMilitaryService.Id, militaryServiceToSave.Id);
            Assert.AreEqual(savedMilitaryService.Name, militaryServiceToSave.Name);
            Assert.AreEqual(savedMilitaryService.Abbreviation, militaryServiceToSave.Abbreviation);
            Assert.AreEqual(savedMilitaryService.Archived, militaryServiceToSave.Archived);
        }

        /// <summary>
        /// Ensure that when a <see cref="MilitaryService"/> is passed to the Archive service
        /// that the archive field is set to true.
        /// </summary>
        [TestMethod]
        public void Archive_GivenMilitaryService_SaveAsArchived()
        {
            var militaryServiceToSave = new MilitaryServiceViewModel { Id = 5, Name = "Test Service", Abbreviation = "TE" };
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);

            service.Archive(militaryServiceToSave.ToDomainModel());

            _mockMilitaryServiceRepo.Verify(
                repo => repo
                .Archive(It.IsAny<MilitaryService>(), true), Times.Once);
        }

        /// <summary>
        /// Ensure that when a <see cref="MilitaryService"/> is passed to the Archive service
        /// that the archive field is set to true.
        /// </summary>
        [TestMethod]
        public void UnArchive_GivenMilitaryService_SaveAsArchived()
        {
            var militaryServiceToSave = new MilitaryServiceViewModel { Id = 5, Name = "Test Service", Abbreviation = "TE" };
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);

            service.Archive(militaryServiceToSave.ToDomainModel(), false);

            _mockMilitaryServiceRepo.Verify(
                repo => repo
                .Archive(It.IsAny<MilitaryService>(), false), Times.Once);
        }

        /// <summary>
        /// Ensures that when a null Military Service is provided to the <see cref="BaseDbEntityService{T}.Save(T)"/> method,
        /// a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Save_GivenNull_ThrowsModelInvalidException()
        {
            var service = new MilitaryServiceService(_mockUnitOfWork.Object);

            try
            {
                service.Save(null);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == "entity"));
            }
        }
    }
}
