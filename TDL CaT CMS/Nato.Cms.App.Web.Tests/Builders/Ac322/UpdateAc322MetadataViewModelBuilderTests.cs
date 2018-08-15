using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Builders.Ac322
{
    /// <summary>
    /// Tests for the <see cref="UpdateAc322MetadataViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class UpdateAc322MetadataViewModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private UpdateAc322MetadataViewModelBuilder _builderToTest;

        /// <summary>
        /// Model builder for use in tests.
        /// </summary>
        private ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Model builder for use in tests.
        /// </summary>
        private ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IClassificationService> _classificationService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _classificationService = new Mock<IClassificationService>();
            var releasabilityService = new Mock<IReleasabilityService>();
            var nationService = new Mock<INationService>();
            var communityService = new Mock<ICommunityService>();

            var classifications = new List<Classification>()
            {
                ClassificationModels.GetValidClassification(1),
                ClassificationModels.GetValidClassification(2),
                ClassificationModels.GetValidClassification(3)
            };

            var releasabilities = new List<Releasability>()
            {
                ReleasabilityModels.GetValidReleasability(1),
                ReleasabilityModels.GetValidReleasability(2),
                ReleasabilityModels.GetValidReleasability(3)
            };

            var nations = new List<Nation>()
            {
                NationModels.GetValidNation(1),
                NationModels.GetValidNation(2),
                NationModels.GetValidNation(3)
            };

            var communities = new List<Community>()
            {
                CommunityModels.GetValidCommunity()
            };

            _classificationService.Setup(x => x.Get()).Returns(classifications);
            _classificationService.Setup(x => x.GetAll(false)).Returns(classifications.AsQueryable());
            releasabilityService.Setup(x => x.Get()).Returns(releasabilities);
            releasabilityService.Setup(x => x.GetAll(false)).Returns(releasabilities.AsQueryable());
            nationService.Setup(x => x.Get()).Returns(nations);
            nationService.Setup(x => x.GetAll(false)).Returns(nations.AsQueryable());
            communityService.Setup(x => x.Get()).Returns(communities);
            communityService.Setup(x => x.GetAll(false)).Returns(communities.AsQueryable());

            _classificationEditorModelBuilder = new ClassificationEditorModelBuilder(_classificationService.Object);
            var releasabilityMembersViewModelBuilder = new ReleasabilityMembersViewModelBuilder(
                communityService.Object,
                nationService.Object);
            _releasabilityEditorModelBuilder = new ReleasabilityEditorModelBuilder(
                releasabilityService.Object,
                releasabilityMembersViewModelBuilder);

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
            mockUnitOfWork.RegisterMockRepository(mockUserRepository.Object);

            _builderToTest = new UpdateAc322MetadataViewModelBuilder(
                mockUnitOfWork.Object,
                UserModels.GetValidUser(50),
                _classificationEditorModelBuilder,
                _releasabilityEditorModelBuilder,
                _classificationService.Object);
        }

        /// <summary>
        /// Ensures that when creating a new instance of the builder and giving it a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateAc322MetadataViewModelBuilder(
                    null,
                    UserModels.GetValidUser(50),
                    _classificationEditorModelBuilder,
                    _releasabilityEditorModelBuilder,
                    _classificationService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when creating a new instance of the builder and giving it a null <see cref="ClassificationEditorModelBuilder"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullClassificationEditorModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateAc322MetadataViewModelBuilder(
                    new Mock<UnitOfWork>().Object,
                    UserModels.GetValidUser(50),
                    null,
                    _releasabilityEditorModelBuilder,
                    _classificationService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("classificationEditorModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when creating a new instance of the builder and giving a null <see cref="ReleasabilityEditorModelBuilder"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullReleasabilityEditorModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateAc322MetadataViewModelBuilder(
                    new Mock<UnitOfWork>().Object,
                    UserModels.GetValidUser(50),
                    _classificationEditorModelBuilder,
                    null,
                    _classificationService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("releasabilityEditorModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the Build() method without setting the document, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDocument_ThrowsBuilderException()
        {
            try
            {
                _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the Build() method without setting the current user, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingCurrentUser_ThrowsBuilderException()
        {
            try
            {
                _builderToTest
                    .WithDocument(DocumentModels.GetValidAc322DocumentModel())
                    .Build();
                Assert.Fail($"{nameof(BuilderException)}, not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the Build() method after setting all the neccessary parameters, it returns a built view model.
        /// </summary>
        [TestMethod]
        public void Build_SettingValidParameters_ReturnsViewModel()
        {
            var domainModel = new Ac322Document(
                2018,
                1000,
                Ac322DocumentSubType.Document,
                CommunityModels.GetValidCommunity(),
                GroupModels.GetValidCapabilityTeamGroup(),
                UserModels.GetValidUser(1),
                "AC322-DOCUMENT",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType());

            domainModel.Title = "Document";
            domainModel.ActionSheetRequired = false;
            domainModel.FrenchTranslationRequired = false;
            var actionOfficers = new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2),
                UserModels.GetValidUser(3)
            };
            domainModel.ActionOfficers = actionOfficers;
            domainModel.ActionType = ImsDocumentActionType.CommentPeriod;
            domainModel.EndOfCommentOrSilence = DateTime.UtcNow.AddDays(10);
            var revision = RevisionModels.GetValidRevision();
            revision.Classification = ClassificationModels.GetValidClassification(1);
            revision.Releasability = ReleasabilityModels.GetValidReleasability(1);
            domainModel.Revisions.Clear();
            domainModel.Revisions.Add(revision);
            domainModel.Addressee = "Addressee";

            var viewModel = _builderToTest
                .WithDocument(domainModel)
                .Build();

            Assert.AreEqual(domainModel.Title, viewModel.Title);
            Assert.AreEqual(domainModel.ActionSheetRequired, viewModel.ActionSheetRequired);
            Assert.AreEqual(domainModel.FrenchTranslationRequired, viewModel.FrenchTranslationRequired);
            Assert.AreEqual(domainModel.ActionOfficers.Count, viewModel.ActionOfficers.SelectedUsers.Count);
            Assert.AreEqual(domainModel.ActionType, viewModel.ActionType);
            Assert.AreEqual(domainModel.EndOfCommentOrSilence.Value.Year, viewModel.EndOfCommentOrSilence.Value.Year);
            Assert.AreEqual(domainModel.EndOfCommentOrSilence.Value.Month, viewModel.EndOfCommentOrSilence.Value.Month);
            Assert.AreEqual(domainModel.EndOfCommentOrSilence.Value.Day, viewModel.EndOfCommentOrSilence.Value.Day);
            Assert.AreEqual(domainModel.Addressee, viewModel.Addressee);
        }
    }
}
