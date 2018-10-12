using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Mcm;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Documents.UpdateDocumentDetailsViewModels.Mcm
{
    /// <summary>
    /// Tests for the <see cref="UpdateMcmDetailsViewModelBuilder"/>
    /// </summary>
    [TestClass]
    public class UpdateMcmDetailsViewModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private UpdateMcmDetailsViewModelBuilder _builderToTest;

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

            _builderToTest = new UpdateMcmDetailsViewModelBuilder(
                mockUnitOfWork.Object,
                UserModels.GetValidUser(50),
                _classificationEditorModelBuilder,
                _releasabilityEditorModelBuilder);
        }

        /// <summary>
        /// Ensures that when creating a new instance of the builder and giving it a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateMcmDetailsViewModelBuilder(
                    null,
                    UserModels.GetValidUser(50),
                    _classificationEditorModelBuilder,
                    _releasabilityEditorModelBuilder);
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
                var builder = new UpdateMcmDetailsViewModelBuilder(
                    new Mock<UnitOfWork>().Object,
                    UserModels.GetValidUser(50),
                    null,
                    _releasabilityEditorModelBuilder);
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
                var builder = new UpdateMcmDetailsViewModelBuilder(
                    new Mock<UnitOfWork>().Object,
                    UserModels.GetValidUser(50),
                    _classificationEditorModelBuilder,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("releasabilityEditorModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the Build() method without setting the document, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDocument_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the Build() method after setting all the neccessary parameters, it returns a built view model.
        /// </summary>
        [TestMethod]
        public void Build_SettingValidParameters_ReturnsViewModel()
        {
            var domainModel = new McmDocument(
                GroupModels.GetValidCapabilityTeamGroup(),
                UserModels.GetValidUser(1),
                "DOCUMENT",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType(),
                1);

            domainModel.Title = "Document";
            domainModel.FrenchTranslationRequired = false;
            var actionOfficers = new List<User>()
            {
                UserModels.GetValidUser(1),
                UserModels.GetValidUser(2),
                UserModels.GetValidUser(3)
            };
            domainModel.ActionOfficers = actionOfficers;
            var revision = RevisionModels.GetValidRevision();
            revision.Classification = ClassificationModels.GetValidClassification(1);
            revision.Releasability = ReleasabilityModels.GetValidReleasability(1);
            domainModel.Revisions.Clear();
            domainModel.Revisions.Add(revision);

            var viewModel = _builderToTest
                .WithMcmDocument(domainModel)
                .Build();

            Assert.AreEqual(domainModel.Title, viewModel.Title);
            Assert.AreEqual(domainModel.FrenchTranslationRequired, viewModel.FrenchTranslationRequired);
            Assert.AreEqual(domainModel.ActionOfficers.Count, viewModel.ActionOfficers.SelectedItems.Count);
        }
    }
}
