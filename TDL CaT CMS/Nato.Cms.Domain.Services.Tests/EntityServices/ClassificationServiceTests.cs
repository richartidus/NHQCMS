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
            var classification = new Classification(ClassificationModels.GetValidClassification(1).Name, 0);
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
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="Classification"/> is
        /// provided that has the same <see cref="Classification.Name"/> value as an existing entity, regardless
        /// of casing.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNameWithUpperCase_ThrowsModelInvalidException()
        {
            var classificationName = ClassificationModels.GetValidClassification(1).Name.ToUpper();
            var classification = new Classification(classificationName, 0);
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
        /// Ensures that when given a public <see cref="Classification"/>, a <see cref="InvalidOperationException"/> gets thrown as public <see cref="Classification"/>s are not allowed to be modified.
        /// </summary>
        [TestMethod]
        public void Save_GivenPublicClassification_ThrowsInvalidOperationException()
        {
            var publicClassification = new Classification("Public")
            {
                Position = 3
            };

            var classifications = new List<Classification>
            {
                publicClassification
            };

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);

            _mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            var expectedExceptionMessage = $"Cannot create/modify/delete Classifications named {Classification.PublicName}";

            try
            {
                classificationService.Save(publicClassification);
                Assert.Fail($"{nameof(InvalidOperationException)} not thrown.");
            }
            catch (InvalidOperationException ex)
            {
                Assert.AreEqual(expectedExceptionMessage, ex.Message);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="Classification"/> is saved successfully if it is valid.
        /// </summary>
        [TestMethod]
        public void Save_GivenClassification_SavesClassification()
        {
            var savedClassification = default(Classification);
            var classificationToSave = new Classification("Example Classification For Testing", 4);
            var service = new ClassificationService(_mockUnitOfWork.Object);

            _mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Classification>()
                .Save(It.IsAny<Classification>()))
                .Callback<Classification>((classification) => savedClassification = classification);

            service.Save(classificationToSave);

            Assert.AreEqual(classificationToSave.Id, savedClassification.Id);
            Assert.AreEqual(classificationToSave.Name, savedClassification.Name);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseDbEntityService{T}.Archive(T, bool)"/> method can archive models,
        /// when true is provided.
        /// </summary>
        [TestMethod]
        public void Archive_GivenTrueArchive_Archives()
        {
            var unarchivedClasssification = ClassificationModels.GetValidClassification(1);
            var classificationService = new ClassificationService(_mockUnitOfWork.Object);

            classificationService.Archive(unarchivedClasssification);

            _mockClassificationRepo.Verify(repo => repo.Archive(unarchivedClasssification, true), Times.Once);
        }

        /// <summary>
        /// Ensures that the <see cref="BaseDbEntityService{T}.Archive(T, bool)"/> method can archive models,
        /// when false is provided.
        [TestMethod]
        public void Archive_GivenFalseArchive_Unarchives()
        {
            var archivedClassification = ClassificationModels.GetValidClassification(1);
            archivedClassification.Archived = true;

            var classifcationService = new ClassificationService(_mockUnitOfWork.Object);

            classifcationService.Archive(archivedClassification, false);

            _mockClassificationRepo.Verify(repo => repo.Archive(archivedClassification, false), Times.Once);
        }
    }
}
