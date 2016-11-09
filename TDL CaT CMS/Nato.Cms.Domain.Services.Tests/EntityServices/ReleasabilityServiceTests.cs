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
    /// Tests for the <see cref="ReleasabilityService"/>.
    /// </summary>
    public class ReleasabilityServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="Releasability"/> entities.
        /// </summary>
        private Mock<GenericRepository<Releasability>> _mockReleasabilityRepo;

        /// <summary>
        /// Initializes the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var releasabilities = new List<Releasability>()
            {
                ReleasabilityModels.GetValidReleasability(1),
                ReleasabilityModels.GetValidReleasability(2),
                ReleasabilityModels.GetValidReleasability(3),
                new Releasability("Example Archived Releasability", 4)
                {
                    Archived = true
                },
                new Releasability("Originators Choice", 5)
            };

            _mockReleasabilityRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Releasability>, Releasability>(releasabilities);
            _mockUnitOfWork.RegisterMockRepository(_mockReleasabilityRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided to the <see cref="ReleasabilityService"/>.
        /// </summary>
        [TestMethod]
        public void Save_GiveNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var releasabilityService = new ReleasabilityService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("entity", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if a <see cref="Releasability"/> is saved that has an existing <see cref="Releasability.Name"/>
        /// property, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateName_ThrowsModelInvalidException()
        {
            var releasabilityToSave = new Releasability("Valid Releasability");
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            try
            {
                releasabilityService.Save(releasabilityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(releasabilityToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that if a <see cref="Releasability"/> is saved that has an existing <see cref="Releasability.Name"/>
        /// property, regardless of casing, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateNameUpperCase_ThrowsModelInvalidException()
        {
            var releasabilityToSave = new Releasability("VALID RELEASABILITY");
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            try
            {
                releasabilityService.Save(releasabilityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(releasabilityToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that calling the <see cref="BaseDbEntityService{T}.Save(T)"/> method on an existing <see cref="Releasability"/>
        /// updates the entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingEntity_Updates()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Unique Releasability", 1)
            {
                Nations = new List<Nation>() { NationModels.GetValidNation() },
                Communities = new List<Community> { CommunityModels.GetValidCommunity() }
            };

            releasabilityService.Save(releasabilityToSave);

            _mockReleasabilityRepo.Verify(repo => repo.Save(releasabilityToSave));
        }

        /// <summary>
        /// Ensures that calling the <see cref="BaseDbEntityService{T}"/> method on an existing entity, whilst providing
        /// the same <see cref="Releasability.Name"/> value, still updates the entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingEntityWithSameName_Updates()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Valid Releasability", 1)
            {
                Nations = new List<Nation>() { NationModels.GetValidNation() },
                Communities = new List<Community> { CommunityModels.GetValidCommunity() }
            };

            releasabilityService.Save(releasabilityToSave);

            _mockReleasabilityRepo.Verify(repo => repo.Save(releasabilityToSave));
        }

        /// <summary>
        /// Ensures that calling the <see cref="BaseDbEntityService{T}"/> method for an entity, whilst containing the same
        /// <see cref="Releasability.Name"/> value as an entity that is archived, throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void Save_GivenNameOfArchivedEntity_ThrowsModelInvalidException()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Example Archived Releasabilty");
            try
            {
                releasabilityService.Save(releasabilityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(releasabilityToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that if no <see cref="Community"/> or <see cref="Nation"/> entities are selected,
        /// a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Save_NoNationsOrCommunitiesSelected_ThrowsModelInvalidException()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Example Releasability")
            {
                Communities = new List<Community>(),
                Nations = new List<Nation>()
            };
            try
            {
                releasabilityService.Save(releasabilityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == string.Empty));
            }
        }

        /// <summary>
        /// Ensures that if a <see cref="Nation"/> has been selected, but a <see cref="Community"/> has not,
        /// the entity is saved successfully.
        /// </summary>
        [TestMethod]
        public void Save_NoCommunitiesButNationSelected_Saves()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Example Releasability")
            {
                Communities = new List<Community>(),
                Nations = new List<Nation>() { NationModels.GetValidNation() }
            };

            releasabilityService.Save(releasabilityToSave);

            _mockReleasabilityRepo.Verify(repo => repo.Save(releasabilityToSave), Times.Once);
        }

        /// <summary>
        /// Ensures that if a <see cref="Community"/> has been selected, but a <see cref="Nation"/> has not,
        /// the entity is saved successfully.
        /// </summary>
        [TestMethod]
        public void Save_NoNationsButCommunitySelected_Saves()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            var releasabilityToSave = new Releasability("Example Releasability")
            {
                Communities = new List<Community>()
                {
                    CommunityModels.GetValidCommunity()
                },
                Nations = new List<Nation>()
            };

            releasabilityService.Save(releasabilityToSave);

            _mockReleasabilityRepo.Verify(repo => repo.Save(releasabilityToSave), Times.Once);
        }

        [TestMethod]
        public void Get_IfOriginatorsChoice_ThrowsEntityNotFoundException()
        {
            var releasabilityService = new ReleasabilityService(_mockUnitOfWork.Object);
            try
            {
                var originatorsChoice = releasabilityService.Get(5);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected
            }
        }
    }
}
