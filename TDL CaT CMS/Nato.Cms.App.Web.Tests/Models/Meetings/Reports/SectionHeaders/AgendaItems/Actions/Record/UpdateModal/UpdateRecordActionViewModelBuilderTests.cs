using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal
{
    /// <summary>
    /// Tests for the <see cref="UpdateRecordActionViewModelBuilder"/>
    /// </summary>
    [TestClass]
    public class UpdateRecordActionViewModelBuilderTests
    {
        /// <summary>
        /// Mock builder for use in tests.
        /// </summary>
        private ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Mock builder for use in tests.
        /// </summary>
        private ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// The builder to test.
        /// </summary>
        private UpdateRecordActionViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            // Mocking community service.
            var communityService = new Mock<ICommunityService>();
            var communities = new List<Community>()
            {
                CommunityModels.GetValidCommunity(1),
                CommunityModels.GetValidCommunity(2),
                CommunityModels.GetValidCommunity(3),
            };
            communityService.Setup(x => x.GetAll(false))
                .Returns(communities.AsQueryable());
            communityService.Setup(x => x.Get(It.IsAny<int>(), false))
                .Returns(CommunityModels.GetValidCommunity());

            // Mocking nation service.
            var nationService = new Mock<INationService>();
            var nations = new List<Nation>()
            {
                NationModels.GetValidNation(1),
                NationModels.GetValidNation(2),
                NationModels.GetValidNation(3)
            };
            nationService.Setup(x => x.GetAll(false))
                .Returns(nations.AsQueryable());
            nationService.Setup(x => x.Get(It.IsAny<int>(), false))
                .Returns(NationModels.GetValidNation());

            // Mocking releasability service.
            var releasabilityService = new Mock<IReleasabilityService>();
            var releasabilities = new List<Releasability>()
            {
                ReleasabilityModels.GetValidReleasability(1),
                ReleasabilityModels.GetValidReleasability(2),
                ReleasabilityModels.GetValidReleasability(3)
            };
            releasabilityService.Setup(x => x.GetAll(false))
                .Returns(releasabilities.AsQueryable());
            releasabilityService.Setup(x => x.Get(It.IsAny<int>(), false))
                .Returns(ReleasabilityModels.GetValidReleasability());

            // Mocking classification service.
            var classificationService = new Mock<IClassificationService>();
            var classifications = new List<Classification>()
            {
                ClassificationModels.GetValidClassification(1),
                ClassificationModels.GetValidClassification(2),
                ClassificationModels.GetValidClassification(3)
            };
            classificationService.Setup(x => x.GetAll(false))
                .Returns(classifications.AsQueryable());
            classificationService.Setup(x => x.Get(It.IsAny<int>(), false))
                .Returns(ClassificationModels.GetValidClassification());

            // Instantiating builders.
            var releasabilityMembersViewModelBuilder = new ReleasabilityMembersViewModelBuilder(
                communityService.Object,
                nationService.Object);
            _releasabilityEditorModelBuilder = new ReleasabilityEditorModelBuilder(
                releasabilityService.Object,
                releasabilityMembersViewModelBuilder);
            _classificationEditorModelBuilder = new ClassificationEditorModelBuilder(
                classificationService.Object);
            _builderToTest = new UpdateRecordActionViewModelBuilder(
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder,
                UserModels.GetValidUser());
        }

        /// <summary>
        /// Ensures that when creating an instance of the builder and giving it a null ReleasabilityEditorModelBuilder, it throws an ArgumentNullException.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullReleasabilityEditorModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateRecordActionViewModelBuilder(
                    null,
                    _classificationEditorModelBuilder,
                    UserModels.GetValidUser());
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("releasabilityEditorModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when creating an instance of the builder and giving it a null ClassificationEditorModelBuilder, it throws an ArgumentNullException.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullClassificationEditorModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateRecordActionViewModelBuilder(
                    _releasabilityEditorModelBuilder,
                    null,
                    UserModels.GetValidUser());
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("classificationEditorModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when creating an instance of the builder and giving it a null current user, it throws an ArgumentNullException.
        /// </summary>
        [TestMethod]
        public void InstanceBuilder_GivenNullCurrentUser_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new UpdateRecordActionViewModelBuilder(
                    _releasabilityEditorModelBuilder,
                    _classificationEditorModelBuilder,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("currentUser", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling build and correctly setting an <see cref="AgendaAction"/>, it returns a built view model.
        /// </summary>
        [TestMethod]
        public void Build_WithRecordAction_ReturnsBuiltViewModel()
        {
            var recordAction = new RecordAction(5)
            {
                Description = "Agenda",
                State = AgendaItemElementState.Open,
                RecordAgendaItem = new RecordAgendaItem(5)
            };
            var viewModel = _builderToTest
                .WithRecordAction(recordAction)
                .Build();

            Assert.AreEqual(recordAction.Id, viewModel.Id);
            Assert.AreEqual(recordAction.Description, viewModel.Description);
            Assert.AreEqual(recordAction.State, viewModel.State);
            Assert.AreEqual(recordAction.RecordAgendaItem.Id, viewModel.RecordAgendaItemId);
        }

        /// <summary>
        /// Ensures that when calling build and correctly setting a selected <see cref="Classification"/>, it returns a build view model with that Classification selected.
        /// </summary>
        [TestMethod]
        public void Build_WithSelectedClassification_ReturnsViewModelWithSelectedClassification()
        {
            var classification = new Classification("NATO Restricted", 5);
            var viewModel = _builderToTest
                .SetSelectedClassification(classification)
                .Build();

            var selectedClassification = viewModel.Classification.Classifications.SelectedValue as int?;

            Assert.AreEqual(classification.Id, selectedClassification);
        }

        /// <summary>
        /// Ensures that when calling build and correctly setting a selected <see cref="Releasability"/>, it returns a build view model with that Releasability selected.
        /// </summary>
        [TestMethod]
        public void Build_WithSelectedReleasability_ReturnsViewModelWithSelectedReleasability()
        {
            var releasability = new Releasability("NATO Restricted", 5);
            var viewModel = _builderToTest
                .SetSelectedReleasability(releasability)
                .Build();

            var selectedReleasability = viewModel.Releasability.ReleasabilityId.Value;

            Assert.AreEqual(releasability.Id, selectedReleasability);
        }
    }
}
