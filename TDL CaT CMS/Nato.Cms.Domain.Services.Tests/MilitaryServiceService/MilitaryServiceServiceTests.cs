using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.Tests.MilitaryServiceService
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceServiceTests"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceServiceTests
    {
        /// <summary>
        /// Test that saving with an incorrect abbreviation within the model state
        /// throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void SaveMilitaryService_GivenAbbreviationThatExists_ThrowsModelStateException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var militaryServiceToSave = new MilitaryServiceViewModel() { Id = 1, Name = "Test Service 2", Abbreviation = "POP" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfWork.Object);
            try
            {
                service.SaveMilitaryService(militaryServiceToSave.ToDomainModel());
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
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSave = new MilitaryServiceViewModel() { Id = 1, Abbreviation = "BLA", Name = "Test Service 2" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            try
            {
                service.SaveMilitaryService(militaryServiceToSave.ToDomainModel());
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
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSave = new MilitaryServiceViewModel() { Id = 5, Name = "Test Service 5" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            mockUnitOfwork.Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>().Save(It.IsAny<MilitaryService>())).Callback<MilitaryService>((mService) => savedMilitaryService = mService);

            service.SaveMilitaryService(militaryServiceToSave.ToDomainModel());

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
            var savedMilitaryService = default(MilitaryService);
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSave = new MilitaryServiceViewModel() { Id = 5, Name = "Test Service 5" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            mockUnitOfwork.Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>()
                .Save(It.IsAny<MilitaryService>()))
                .Callback<MilitaryService>((mService) => savedMilitaryService = mService);

            service.Archive(militaryServiceToSave.ToDomainModel());

            Assert.IsTrue(savedMilitaryService.Archived);
        }

        /// <summary>
        /// Ensure that when a <see cref="MilitaryService"/> is passed to the Archive service
        /// that the archive field is set to true.
        /// </summary>
        [TestMethod]
        public void UnArchive_GivenMilitaryService_SaveAsArchived()
        {
            var savedMilitaryService = default(MilitaryService);
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSave = new MilitaryServiceViewModel() { Id = 5, Name = "Test Service 5" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            mockUnitOfwork.Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>()
                .Save(It.IsAny<MilitaryService>()))
                .Callback<MilitaryService>((mService) => savedMilitaryService = mService);

            service.UnArchive(militaryServiceToSave.ToDomainModel());

            Assert.IsFalse(savedMilitaryService.Archived);
        }

        /// <summary>
        /// Return a test <see cref="UnitOfWork"/> object for use in tests.
        /// </summary>
        /// <returns>Test <see cref="UnitOfWork"/> object.</returns>
        private Mock<UnitOfWork> GetTestUnitOfWork()
        {
            var militaryServices = new List<MilitaryService>()
            {
                new MilitaryService(1) { Abbreviation = "TES", Name = "Test Service 1" },
                new MilitaryService(2) { Abbreviation = "POP", Name = "Test Service 2" },
                new MilitaryService(3) { Abbreviation = "HIP", Name = "Test Service 3" }
            };
            var mockMilitaryServiceRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MilitaryService>, MilitaryService>(militaryServices);
            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>()).Returns(mockMilitaryServiceRepo.Object);
            return mockUnitOfWork;
        }
    }
}
