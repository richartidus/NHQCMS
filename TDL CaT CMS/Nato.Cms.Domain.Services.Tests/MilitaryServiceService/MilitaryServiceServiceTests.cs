using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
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
        /// Test that requesting an abbreviation check returns true if the abbreviation is present.
        /// </summary>
        [TestMethod]
        public void AbbreviationExists_GivenAbbreviation_ReturnsTrueIfContains()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var militaryServiceToSearch = new MilitaryServiceViewModel() { Id = 1, Abbreviation = "hip" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfWork.Object);
            var exists = service.AbbreviationExists(militaryServiceToSearch.ToDomainModel());
            Assert.IsTrue(exists);
        }

        /// <summary>
        /// Test that requesting an abbreviation check returns false if the abbreviation is not present.
        /// </summary>
        [TestMethod]
        public void AbbreviationExists_GivenAbbreviation_ReturnsFalseIfNotContains()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var militaryServiceToSearch = new MilitaryServiceViewModel() { Id = 1, Abbreviation = "TES" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfWork.Object);
            var exists = service.AbbreviationExists(militaryServiceToSearch.ToDomainModel());
            Assert.IsFalse(exists);
        }

        /// <summary>
        /// Test that requesting a name check returns true if the name is present.
        /// </summary>
        [TestMethod]
        public void NameExists_GivenName_ReturnsTrueIfContains()
        {
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSearch = new MilitaryServiceViewModel() { Id = 1, Name = "Test Service 3" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            var exists = service.NameExists(militaryServiceToSearch.ToDomainModel());
            Assert.IsTrue(exists);
        }

        /// <summary>
        /// Test that requesting a name check returns false if the name is not present.
        /// </summary>
        public void NameExists_GivenName_ReturnsFalseIfNotContains()
        {
            var mockUnitOfwork = GetTestUnitOfWork();
            var militaryServiceToSearch = new MilitaryServiceViewModel() { Id = 1, Name = "Test Service 1" };
            var service = new MilitaryServices.MilitaryServiceService(mockUnitOfwork.Object);
            var exists = service.NameExists(militaryServiceToSearch.ToDomainModel());
            Assert.IsFalse(exists);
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
