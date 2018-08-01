using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Builders.Editors
{
    /// <summary>
    /// Tests for <see cref="ClassificationEditorModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class ClassificationEditorModelBuilderTests
    {
        /// <summary>
        /// Service for use in tests.
        /// </summary>
        private IClassificationService _classificationService;

        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Mock repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<Classification>> _mockClassificationRepository;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            var sampleClassifications = new List<Classification>()
            {
                ClassificationModels.GetValidClassification(1),
                ClassificationModels.GetValidClassification(2),
                ClassificationModels.GetPublicClassification(3)
            };

            _mockClassificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(sampleClassifications);

            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _mockUnitOfWork.RegisterMockRepository(_mockClassificationRepository.Object);

            _classificationService = new ClassificationService(_mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when instancing the builder given a null service, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new ClassificationEditorModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("classificationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling 'SetSelectedClassification()' given an Id, it returns the <see cref="SelectList"/> with the given Id as the selected <see cref="Classification"/>.
        /// </summary>
        [TestMethod]
        public void Build_SetSelectedClassification_SetsSelectedClassification()
        {
            var builder = new ClassificationEditorModelBuilder(_classificationService);
            const int expectedOutcome = 7;

            var output = builder
                .SetSelectedClassification(expectedOutcome)
                .Build();

            Assert.AreEqual(output.Classifications.SelectedValue, expectedOutcome);
        }

        /// <summary>
        /// Ensures that when calling Build, it returns a built model.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingSelectedClassification_ReturnsBuiltModel()
        {
            var builder = new ClassificationEditorModelBuilder(_classificationService);
            var model = builder.Build();

            Assert.IsNotNull(model.Classifications);
            Assert.IsNull(model.Classifications.SelectedValue);
        }
    }
}
