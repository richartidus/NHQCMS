using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imstam;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Documents.UpdateDocumentDetailsViewModels.Imstam
{
    /// <summary>
    /// Test cases for the <see cref="UpdateImstamDetailsDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class UpdateImstamDetailsDomainModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private UpdateImstamDetailsDomainModelBuilder _builderToTest;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IClassificationService> _mockClassificationService;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IReleasabilityService> _mockReleasabilityService;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IImsDocumentService> _mockImsDocumentService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            // Mocking ImstamDocument.
            var sampleImstamDocument = DocumentModels.GetValidImstamDocument();
            if (!sampleImstamDocument.Revisions.Any())
            {
                sampleImstamDocument.Revisions.Add(RevisionModels.GetValidRevision());
            }

            // Mocking Releasability Repository.
            var mockReleasabilityRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Releasability>, Releasability>(new[] { ReleasabilityModels.GetValidReleasability(1) });

            // Mocking Classification Repository.
            var mockClassificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(new[] { ClassificationModels.GetValidClassification(1) });

            // Mock User Repository.
            var sampleUsers = new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2),
                UserModels.GetValidUser(3),
                UserModels.GetValidUser(4),
                UserModels.GetValidUser(5)
            };

            // Mocking User Repository.
            var mockUserRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(sampleUsers.AsEnumerable());

            // Registering the mock repositories with the mock unit of work.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockReleasabilityRepository.Object);
            mockUnitOfWork.RegisterMockRepository(mockClassificationRepository.Object);
            mockUnitOfWork.RegisterMockRepository(mockUserRepository.Object);

            // Initializing the mock services.
            _mockClassificationService = new Mock<IClassificationService>();
            _mockReleasabilityService = new Mock<IReleasabilityService>();
            _mockImsDocumentService = new Mock<IImsDocumentService>();

            // Setup service methods.
            _mockReleasabilityService.Setup(x => x.GetNoneReleasability()).Returns(new Releasability("None", 1));
            _mockClassificationService.Setup(x => x.Get(It.IsAny<int>(), false)).Returns(ClassificationModels.GetValidClassification());
            _mockImsDocumentService.Setup(x => x.Get(It.IsAny<int>(), false)).Returns(sampleImstamDocument);

            // Creating a new instance of the builder and passing in the mock unit of work with the mocked repositories.
            _builderToTest = new UpdateImstamDetailsDomainModelBuilder(mockUnitOfWork.Object, _mockClassificationService.Object, _mockReleasabilityService.Object, _mockImsDocumentService.Object);
        }

        /// <summary>
        /// Ensures that when creating a new instance of the <see cref="UpdateImstamDetailsDomainModelBuilder"/> and giving it null unitOfWork, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateImstamDetailsDomainModelBuilder(UnitOfWorkMocker.MockUnitOfWork().Object, null, null, null);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("classificationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the build method without setting the view model, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingViewModel_ThrowsBuilderException()
        {
            try
            {
                _builderToTest.Build();
                Assert.Fail($"{nameof(BuilderException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_viewModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the builder builds the domain model properly.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidViewModel_ReturnsBuiltDomainModel()
        {
            // Arrange.
            var actionOfficers = new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2),
                UserModels.GetValidUser(3)
            };

            var viewModel = new UpdateImstamDetailsViewModel()
            {
                DocumentId = 1,
                Title = "Imstam Document",
                ActionSheetRequired = false,
                FrenchTranslationRequired = false,
                ActionType = ImsDocumentActionType.CommentPeriod,
                EndOfCommentOrSilence = new DateTimeOffset(new DateTime(
                    2020,
                    1,
                    1)),
                Time = "16:20",
                Addressee = "Mr John Smith, DEU",
                ActionOfficers = new MultipleChoiceSelectListModel(),
                Remarks = "Test Remarks"
            };

            viewModel.ActionOfficers.SelectedItems = actionOfficers.Select(x => x.Id).ToList();
            viewModel.ActionOfficers.SelectedValuesString = "1;2";

            viewModel.Classification = new ClassificationEditorModel()
            {
                ClassificationId = 1
            };

            viewModel.Releasability = new ReleasabilityEditorModel()
            {
                ReleasabilityId = 1
            };

            // Act.
            var domainModel = _builderToTest
                .WithViewModel(viewModel)
                .Build();

            // Assert.
            Assert.AreEqual(viewModel.DocumentId, domainModel.Id);
            Assert.AreEqual(viewModel.Title, domainModel.Title);
            Assert.AreEqual(viewModel.ActionSheetRequired, domainModel.ActionSheetRequired);
            Assert.AreEqual(viewModel.FrenchTranslationRequired, domainModel.FrenchTranslationRequired);
            Assert.AreEqual(viewModel.ActionType, domainModel.ActionType);
            Assert.AreEqual(viewModel.EndOfCommentOrSilence, new DateTimeOffset(new DateTime(
                domainModel.EndOfCommentOrSilence.Value.Year,
                domainModel.EndOfCommentOrSilence.Value.Month,
                domainModel.EndOfCommentOrSilence.Value.Day)));
            Assert.AreEqual(viewModel.Time, domainModel.EndOfCommentOrSilence.Value.TimeOfDay.ToString().Substring(0, 5));
            Assert.AreEqual(viewModel.Remarks, domainModel.Remarks);
        }
    }
}
