using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// Tests for the <see cref="UpdateChangeProposalDomainModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class UpdateChangeProposalDomainModelsBuilderTests
    {
        /// <summary>
        /// Unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Releasability Helper for use in tests.
        /// </summary>
        private ReleasabilityMembersHelper _releasabilityHelper;

        /// <summary>
        /// View model for providing to the builder in tests.
        /// </summary>
        private UpdateChangeProposalDetailsViewModel _viewModel;

        /// <summary>
        /// Mock releasability service for use in tests.
        /// </summary>
        private Mock<IReleasabilityService> _releasabilityService;

        /// <summary>
        /// Setup the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestIntitialize()
        {

            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork()
                .WithRepository(UnitOfWorkMocker.MockReleasabilitySetup)
                .WithRepository(UnitOfWorkMocker.MockChangeProposalSetup)
                .WithRepository(UnitOfWorkMocker.MockClassificationSetup)
                .WithRepository(UnitOfWorkMocker.MockConfigItemSetup);

            _releasabilityHelper = new ReleasabilityMembersHelper(_unitOfWork.Object);

            _releasabilityService = new Mock<IReleasabilityService>();

            _viewModel = new UpdateChangeProposalDetailsViewModel()
            {
                DocumentId = 1,
                Cir = true,
                Ned = DateTime.UtcNow,
                Classification = new ClassificationEditorModel(1),
                Releasability = new ReleasabilityEditorModel { ReleasabilityId = 1 },
                Title = "Example Change Proposal",
                ConfigurationItemId = 1,
                ConfigurationItemEditionId = 1
            };
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided instead of the
        /// <see cref="UnitOfWork"/> parameter.
        /// </summary>
        [TestMethod]
        public void UpdateChangeProposalDomainModelBuilder_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var releasabilityHelper = new ReleasabilityMembersHelper(MockObject.Get<UnitOfWork>());
                var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(null, releasabilityHelper, _releasabilityService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown if null is provided in place of the
        /// <see cref="ReleasabilityMembersHelper"/>.
        /// </summary>
        [TestMethod]
        public void UpdateChangeProposalDomainModelBuilder_GivenNullReleasabilityHelper_ThrowsArgumentNullException()
        {
            try
            {
                var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(MockObject.Get<UnitOfWork>(), null, _releasabilityService.Object);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("releasabilityHelper", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown if null is provided in place of the
        /// <see cref="ReleasabilityMembersHelper"/>.
        /// </summary>
        [TestMethod]
        public void UpdateChangeProposalDomainModelBuilder_GivenNullReleasabilityService_ThrowsArgumentNullException()
        {
            try
            {
                var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(MockObject.Get<UnitOfWork>(), _releasabilityHelper, null);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("releasabilityService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> is thrown if the
        /// <see cref="UpdateChangeProposalDomainModelBuilder.WithViewModel(UpdateChangeProposalDetailsViewModel)"/> is not called
        /// prior to <see cref="UpdateChangeProposalDomainModelBuilder.Build"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutCallingWithViewModel_ThrowsBuilderException()
        {
            var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(_unitOfWork.Object, _releasabilityHelper, _releasabilityService.Object);
            try
            {
                var domainModel = domainModelBuilder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(UpdateChangeProposalDomainModelBuilder.WithViewModel), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when a <see cref="ChangeProposal"/> has multiple revisions, the relevant properties are modified.
        /// </summary>
        [TestMethod]
        public void Build_GivenChangeProposalWithMultipleRevisions_AssignsProperties()
        {
            var revisions = new List<Revision>()
            {
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision()
            };

            _unitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<ChangeProposal>().Get(_viewModel.DocumentId).Revisions)
                .Returns(revisions);

            var updatedChangeProposal = _unitOfWork.Object.GetRepository<ChangeProposal>().Get(_viewModel.DocumentId);
            var expectedReleasability = _unitOfWork.Object.GetRepository<Releasability>().Get(_viewModel.Releasability.ReleasabilityId.Value);
            var expectedClassification = _unitOfWork.Object.GetRepository<Classification>().Get(_viewModel.Classification.ClassificationId.Value);
            var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(_unitOfWork.Object, _releasabilityHelper, _releasabilityService.Object);

            var domainModel = domainModelBuilder.WithViewModel(_viewModel).Build();

            Assert.AreEqual(_viewModel.Ned, domainModel.NatoEffectiveDate);
            Assert.AreEqual(_viewModel.Cir, domainModel.CoordinatedImplementationRequired);
            Assert.AreEqual(expectedReleasability, domainModel.Releasability);
            Assert.AreEqual(expectedClassification, domainModel.Classification);
            Assert.AreEqual(updatedChangeProposal.Title, domainModel.Title);
            Assert.AreEqual(updatedChangeProposal.ConfigurationItem, domainModel.ConfigurationItem);
            Assert.AreEqual(updatedChangeProposal.DocumentNumber, domainModel.DocumentNumber);
        }

        /// <summary>
        /// Ensures that having a single <see cref="Revision"/> attached to a <see cref="ChangeProposal"/> will change
        /// the <see cref="Document.Title"/> property, as well as the standard properties.
        /// </summary>
        [TestMethod]
        public void Build_GivenChangeProposalWithSingleRevisionSameConfigurationItem_AssignsProperties()
        {
            var expectedReleasability = _unitOfWork.Object.GetRepository<Releasability>().Get(_viewModel.Releasability.ReleasabilityId.Value);
            var expectedClassification = _unitOfWork.Object.GetRepository<Classification>().Get(_viewModel.Classification.ClassificationId.Value);
            var expectedConfigurationItem = _unitOfWork.Object.GetRepository<ConfigurationItem>().Get(_viewModel.ConfigurationItemId);
            var domainModelBuilder = new UpdateChangeProposalDomainModelBuilder(_unitOfWork.Object, _releasabilityHelper, _releasabilityService.Object);

            var domainModel = domainModelBuilder.WithViewModel(_viewModel).Build();

            Assert.AreEqual(_viewModel.Ned, domainModel.NatoEffectiveDate);
            Assert.AreEqual(_viewModel.Cir, domainModel.CoordinatedImplementationRequired);
            Assert.AreEqual(expectedReleasability, domainModel.Releasability);
            Assert.AreEqual(expectedClassification, domainModel.Classification);
            Assert.AreEqual(_viewModel.Title, domainModel.Title);
            Assert.AreEqual(expectedConfigurationItem, domainModel.ConfigurationItem);
        }
    }
}
