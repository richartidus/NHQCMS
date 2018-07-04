using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="ClassificationService"/> class.
    /// </summary>
    [TestClass]
    public class ClassificationServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="Classification"/> entities.
        /// </summary>
        private Mock<GenericRepository<Classification>> _mockClassificationRepo;

        /// <summary>
        /// Intializes the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestIntitialize()
        {
            var classifications = new List<Classification>()
            {
                ClassificationModels.GetValidClassification(1),
                ClassificationModels.GetValidClassification(2),
                ClassificationModels.GetValidClassification(3)
            };

            _mockClassificationRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);
            _mockUnitOfWork.RegisterMockRepository(_mockClassificationRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided as a
        /// <see cref="UnitOfWork"/> argument to a <see cref="ClassificationService"/>.
        /// </summary>
        [TestMethod]
        public void ClassificationService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var classificationService = new ClassificationService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(exception.ParamName, "unitOfWork");
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="Classification"/> is
        /// provided that has the same <see cref="Classification.Name"/> value as an existing entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingName_ThrowsModelInvalidException()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);
            var classification = new Classification(ClassificationModels.GetValidClassification(1).Name, 1);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            try
            {
                classificationService.Save(classification);
                Assert.Fail($"{nameof(ModelInvalidException)} Not thrown.");
            }
            catch (ModelInvalidException ex)
            {
                Assert.IsTrue(ex.ModelErrors.Any(error => error.Key == nameof(classification.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="Classification"/> is
        /// provided that has the same <see cref="Classification.Name"/> value as an existing entity, regardless
        /// of casing.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameWithUpperCase_ThrowsModelInvalidException()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);

            var classificationName = ClassificationModels.GetValidClassification(1).Name.ToUpper();
            var classification = new Classification(classificationName, 1);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            try
            {
                classificationService.Save(classification);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(classification.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a null <see cref="Classification"/> is
        /// provided.
        /// </summary>
        [TestMethod]
        public void Save_GivenNull_ThrowsArgumentNullException()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            try
            {
                classificationService.Save(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("classification", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="Classification"/> is saved successfully if it is valid.
        /// </summary>
        [TestMethod]
        public void Save_GivenClassification_SavesClassification()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);

            var savedClassification = default(Classification);
            var classificationToSave = new Classification("Example Classification For Testing", 4);
            var service = new ClassificationService(_mockUnitOfWork.Object);

            service.Save(classificationToSave);

            classificationRepository.Verify(repo => repo.Save(classificationToSave));
        }

        /// <summary>
        /// Ensures that the <see cref="BaseDbEntityService{T}.Archive(T, bool)"/> method can archive models,
        /// when true is provided.
        /// </summary>
        [TestMethod]
        public void Archive_GivenTrueArchive_Archives()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);

            var unarchivedClasssification = ClassificationModels.GetValidClassification(1);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            classificationService.Archive(unarchivedClasssification);

            classificationRepository.Verify(repo => repo.Archive(unarchivedClasssification, true), Times.Once);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseDbEntityService{T}.Archive(T, bool)"/> method can archive models,
        /// when false is provided.
        [TestMethod]
        public void Archive_GivenFalseArchive_Unarchives()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public")
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);

            var archivedClassification = ClassificationModels.GetValidClassification(1);
            archivedClassification.Archived = true;

            var classifcationService = new ClassificationService(_mockUnitOfWork.Object);

            classifcationService.Archive(archivedClassification, false);

            classificationRepository.Verify(repo => repo.Archive(archivedClassification, false), Times.Once);
        }
    }
}
