using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="NatoRankTitle"/> class.
    /// </summary>
    [TestClass]
    public class NatoRankTitleServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private readonly Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="NatoRankTitle"/> entities.
        /// </summary>
        private Mock<GenericRepository<NatoRankTitle>> _mockNatoRankTitleRepo;

        /// <summary>
        /// Initializes the test environment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var natoRankTitles = new List<NatoRankTitle>()
            {
                NatoRankTitleModels.GetValidNatoGrade(),
                NatoRankTitleModels.GetValidRank(),
                NatoRankTitleModels.GetValidTitle()
            };

            _mockNatoRankTitleRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(natoRankTitles);
            _mockUnitOfWork.RegisterMockRepository(_mockNatoRankTitleRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided as a <see cref="UnitOfWork"/>
        /// argument to a <see cref="NatoRankTitleService"/>.
        /// </summary>
        [TestMethod]
        public void NatoRankTitleService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var natoRankTitle = new NatoRankTitleService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(exception.ParamName, "unitOfWork");
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="NatoRankTitle"/> is
        /// provided that has the same <see cref="NatoRankTitle.Name"/> value as an existing entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingName_ThrowsModelInvalidException()
        {
            var natoRankTitle = new NatoRankTitle("A1", RankTitle.NatoGrade);
            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);
            try
            {
                natoRankTitleService.Save(natoRankTitle);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(natoRankTitle.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="NatoRankTitle"/> is provided
        /// that has the same <see cref="NatoRankTitle.Name"/> value as an existing entity, regardless of casing sensitivity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameCaseInsensitive_ThrowsModelInvalidException()
        {
            var natoRankTitle = new NatoRankTitle("a1", RankTitle.NatoGrade);
            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);
            try
            {
                natoRankTitleService.Save(natoRankTitle);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(natoRankTitle.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="NatoRankTitle"/> is provided
        /// that has the same <see cref="NatoRankTitle.Name"/> value as an existing archived entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameArchived_ThrowsModelInvalidException()
        {
            var natoRankTitle = new NatoRankTitle("A1", RankTitle.NatoGrade);

            // Create an archived grade with the same name as above.
            var archivedNatoRankTitle = NatoRankTitleModels.GetValidNatoGrade();
            archivedNatoRankTitle.Name = "A1";
            archivedNatoRankTitle.Archived = true;

            // Add the archived grade to the repository.
            _mockNatoRankTitleRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(new[] { archivedNatoRankTitle });
            _mockUnitOfWork.RegisterMockRepository(_mockNatoRankTitleRepo.Object);

            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);

            try
            {
                natoRankTitleService.Save(natoRankTitle);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(natoRankTitle.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when null is provided as a parameter.
        /// </summary>
        [TestMethod]
        public void Save_GivenNull_ThrowsModelInvalidException()
        {
            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);
            try
            {
                natoRankTitleService.Save(null);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == "entity"));
            }
        }

        /// <summary>
        /// Ensures that the service will update an existing <see cref="NatoRankTitle"/>.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingEntity_Updates()
        {
            var updatedNatoRankOrTitle = default(NatoRankTitle);
            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);
            var natoRankTitle = _mockNatoRankTitleRepo.Object.Get(3);
            natoRankTitle.Name = "Example Rank";
            natoRankTitle.RankOrTitle = RankTitle.Rank;

            _mockNatoRankTitleRepo.Setup(repo => repo.Save(natoRankTitle))
                .Callback<NatoRankTitle>(rankTitle => updatedNatoRankOrTitle = rankTitle);

            natoRankTitleService.Save(natoRankTitle);

            Assert.AreEqual(natoRankTitle, updatedNatoRankOrTitle);
        }

        /// <summary>
        /// Ensures that the service will save a new <see cref="NatoRankTitle"/>.
        /// </summary>
        [TestMethod]
        public void Save_GivenValidEntity_Saves()
        {
            var savedNatoRankOrTitle = default(NatoRankTitle);
            var natoRankTitle = new NatoRankTitle("Example Rank Title", RankTitle.Rank, 4);
            var natoRankTitleService = new NatoRankTitleService(_mockUnitOfWork.Object);

            _mockNatoRankTitleRepo.Setup(repo => repo.Save(natoRankTitle))
                .Callback<NatoRankTitle>(rankTitle => savedNatoRankOrTitle = rankTitle);

            natoRankTitleService.Save(natoRankTitle);

            Assert.AreEqual(natoRankTitle, savedNatoRankOrTitle);
        }
    }
}
