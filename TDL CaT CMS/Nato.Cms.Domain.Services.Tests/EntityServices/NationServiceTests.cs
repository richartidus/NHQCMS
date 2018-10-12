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
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="Nation"/>
    /// </summary>
    [TestClass]
    public class NationServiceTests
    {
        /// <summary>
        /// Mock unit of work for testing ineraction with the database.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Repository containing the <see cref="DocumentOwner"/> entities.
        /// </summary>
        private Mock<GenericRepository<DocumentOwner>> _mockDocumentOwnerRepo;

        /// <summary>
        /// Repository containing the  <see cref="Nation"/> entities.
        /// </summary>
        private Mock<GenericRepository<Nation>> _nationRepo;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IReleasabilityService> _releasabilityService;

        /// <summary>
        /// Constructs the enviornment for testing.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var nations = new List<Nation>()
            {
                new Nation("Test Nation A", 1)
                {
                    Abbreviation = "TEA",
                    ShortAbbreviation = "TA",
                    Communities = new List<Community>()
                    {
                        CommunityModels.GetValidCommunity()
                    }
                },
                new Nation("Test Nation B", 2)
                {
                    Abbreviation = "TEB",
                    ShortAbbreviation = "TB",
                    Communities = new List<Community>()
                    {
                        CommunityModels.GetValidCommunity()
                    }
                },
                new Nation("Test Nation C", 3)
                {
                    Abbreviation = "TEC",
                    ShortAbbreviation = "TC",
                    Communities = new List<Community>()
                    {
                        CommunityModels.GetValidCommunity()
                    }
                },
                new Nation("Test Nation D", 4)
                {
                    Abbreviation = "TED",
                    ShortAbbreviation = "TD",
                    Communities = new List<Community>()
                    {
                        CommunityModels.GetValidCommunity()
                    }
                }
            };

            _mockDocumentOwnerRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<DocumentOwner>, DocumentOwner>(nations);
            _nationRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(nations);
            _mockUnitOfWork.RegisterMockRepository(_mockDocumentOwnerRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(_nationRepo.Object);
            _releasabilityService = new Mock<IReleasabilityService>();
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="DocumentOwner.Name"/>
        /// value already exists within the database.
        /// </summary>
        [TestMethod]
        public void Save_GivenNameThatExists_ThrowsModelInvalidException()
        {
            var nationToSave = new Nation("Test Nation A");
            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());

            try
            {
                nationService.Save(nationToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(nationToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="DocumentOwner.Abbreviation"/>
        /// value already exists within the database.
        /// </summary>
        [TestMethod]
        public void Save_GivenAbbreviationThatExists_ThrowsModelInvalidException()
        {
            var nationToSave = new Nation("Unique Test Nation")
            {
                Abbreviation = "TEA"
            };
            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());

            try
            {
                nationService.Save(nationToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(nationToSave.Abbreviation)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="Nation.ShortAbbreviation"/>
        /// value already exists within the database.
        /// </summary>
        [TestMethod]
        public void Save_GivenShortAbbreviationThatExists_ThrowsModelInvalidException()
        {
            var nationToSave = new Nation("Unique Test Nation")
            {
                ShortAbbreviation = "TA"
            };
            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());

            try
            {
                nationService.Save(nationToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(nationToSave.ShortAbbreviation)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="Nation.Communities"/> does not
        /// have a value selected.
        /// </summary>
        [TestMethod]
        public void Save_GivenNoCommunitySelected_ThrowsModelInvalidException()
        {
            var nationToSave = new Nation("Unique Test Nation")
            {
                Communities = new List<Community>()
            };
            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());

            try
            {
                nationService.Save(nationToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(nationToSave.Communities)));
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="BaseDbEntityService{T}.Save(T)"/> method for a <see cref="Nation"/>
        /// successfully updates an exiting entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNation_UpdatesNation()
        {
            var savedNation = default(Nation);
            var nationToSave = _nationRepo.Object.Get(1) as Nation;
            nationToSave.Name = "Unique Test Nation";

            _nationRepo.Setup(repo => repo.Save(nationToSave))
                .Callback<Nation>(nation => savedNation = nation);

            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());
            nationService.Save(nationToSave);

            Assert.AreEqual(nationToSave, savedNation);
        }

        /// <summary>
        /// Ensures that if a <see cref="Nation"/> is considered valid, it is saved successfully.
        /// </summary>
        [TestMethod]
        public void Save_GivenValidNation_SavesNation()
        {
            var nationToSave = new Nation("Unique Nation")
            {
                Abbreviation = "UNA",
                ShortAbbreviation = "UN",
                Communities = new List<Community>
                {
                    CommunityModels.GetValidCommunity()
                }
            };

            var nationService = new NationService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), _releasabilityService.Object, MockObject.Get<PermissionChecker>());
            nationService.Save(nationToSave);

            _nationRepo.Verify(repo => repo.Save(nationToSave), Times.Once);
        }
    }
}
