using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="NatoAgencyService"/>
    /// </summary>
    [TestClass]
    public class NatoAgencyServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private readonly Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="NatoAgency"/> entities.
        /// </summary>
        private Mock<GenericRepository<NatoAgency>> _mockNatoAgencyRepo;

        /// <summary>
        /// Intializes the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestIntialize()
        {
            var natoAgencies = new List<NatoAgency>()
            {
                NatoAgencyModels.GetValidNatoAgency(1),
                NatoAgencyModels.GetValidNatoAgency(2),
                new NatoAgency("Example NATO Agency", NatoBodyModels.GetValidNatoBody(), 3),
                new NatoAgency("Second Example Agency", NatoBodyModels.GetValidNatoBody(), 4)
                {
                    Archived = true
                }
            };

            _mockNatoAgencyRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(natoAgencies);
            _mockUnitOfWork.RegisterMockRepository(_mockNatoAgencyRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// as a parameter.
        /// </summary>
        [TestMethod]
        public void NatoAgencyService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var natoAgencyService = new NatoAgencyService(null);
                Assert.Fail($"{nameof(natoAgencyService)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when an entity with the same <see cref="NatoAgency.Name"/>
        /// property is attempted to save.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingName_ThrowsModelInvalidException()
        {
            var natoAgency = new NatoAgency("Example NATO Agency", NatoBodyModels.GetValidNatoBody(), 0);
            var natoAgencyService = new NatoAgencyService(_mockUnitOfWork.Object);
            try
            {
                natoAgencyService.Save(natoAgency);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(natoAgency.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when an entity with the same <see cref="NatoAgency.Name"/>
        /// property is attempted to save, but is of a different casing.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameCaseInsensitive_ThrowsModelInvalidException()
        {
            var natoAgency = new NatoAgency("EXAMPLE nato AGENCY", NatoBodyModels.GetValidNatoBody(), 0);
            var natoAgencyService = new NatoAgencyService(_mockUnitOfWork.Object);
            try
            {
                natoAgencyService.Save(natoAgency);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(natoAgency.Name)));
            }
        }

        /// <summary>
        /// Ensures that changing the name on an existing entity saves successfully.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameOfSameEntity_Updates()
        {
            var natoAgencyService = new NatoAgencyService(_mockUnitOfWork.Object);
            var natoAgency = _mockNatoAgencyRepo.Object.Get(3);
            natoAgency.Name = "EXAMPLE NATO AGENCY";

            natoAgencyService.Save(natoAgency);

            _mockNatoAgencyRepo.Verify(repo => repo.Save(natoAgency), Times.Once);
        }

        /// <summary>
        /// Ensures that providing null to the save method throws an <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void Save_GivenNull_ThrowsModelInvalidException()
        {
            var natoAgencyService = new NatoAgencyService(_mockUnitOfWork.Object);
            try
            {
                natoAgencyService.Save(null);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("entity"));
            }
        }

        /// <summary>
        /// Ensures that attempting to save an entity that has the same Name property as an archived entity
        /// throws an <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void Save_GivenNameSameAsArchivedEntity_ThrowsModelInvalidException()
        {
            var natoAgencyService = new NatoAgencyService(_mockUnitOfWork.Object);
            var natoAgency = new NatoAgency("Second Example AGENCY", NatoBodyModels.GetValidNatoBody(), 6);
            try
            {
                natoAgencyService.Save(natoAgency);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey(nameof(natoAgency.Name)));
            }
        }
    }
}
