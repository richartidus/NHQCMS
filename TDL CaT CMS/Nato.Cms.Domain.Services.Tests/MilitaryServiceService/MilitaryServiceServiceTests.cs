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
            var exists = service.AbbreviationExists(militaryServiceToSearch);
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
            var exists = service.AbbreviationExists(militaryServiceToSearch);
            Assert.IsFalse(exists);
        }

        /// <summary>
        /// Return a test <see cref="UnitOfWork"/> object for use in tests.
        /// </summary>
        /// <returns>Test <see cref="UnitOfWork"/> object.</returns>
        private Mock<UnitOfWork> GetTestUnitOfWork()
        {
            var militaryServices = new List<MilitaryService>()
            {
                new MilitaryService(1) { Abbreviation = "TES" },
                new MilitaryService(2) { Abbreviation = "POP" },
                new MilitaryService(3) { Abbreviation = "HIP" }
            };
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var mockMilitaryServiceRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MilitaryService>, MilitaryService>(militaryServices);
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<MilitaryService>()).Returns(mockMilitaryServiceRepo.Object);
            return mockUnitOfWork;
        }
    }
}
