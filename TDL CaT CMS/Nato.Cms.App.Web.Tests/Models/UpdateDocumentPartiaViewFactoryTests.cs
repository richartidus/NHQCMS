using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models
{
    /// <summary>
    /// Tests for the <see cref="UpdateDocumentPartialViewFactory"/> class.
    /// </summary>
    [TestClass]
    public class UpdateDocumentPartiaViewFactoryTests
    {
        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for interaction with the database.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// User for constructing view models.
        /// </summary>
        private User _user;

        /// <summary>
        /// Builder to create releasability editor models.
        /// </summary>
        private ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder to build a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IClassificationService> _classificationService;

        /// <summary>
        /// Setup the enviornment for the tests.
        /// </summary>
        [TestInitialize]
        public void TestIntialize()
        {
            var natoCommunityRepo = UnitOfWorkMocker.MockCommunitySetup();
            var nationRepo = UnitOfWorkMocker.MockNationSetup();
            var releasabilityRepo = UnitOfWorkMocker.MockReleasabilitySetup();

            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _unitOfWork.RegisterMockRepository(natoCommunityRepo.Object);
            _unitOfWork.RegisterMockRepository(nationRepo.Object);
            _unitOfWork.RegisterMockRepository(releasabilityRepo.Object);

            _user = UserModels.GetValidUser();
            _classificationService = new Mock<IClassificationService>();
            _classificationService.Setup(x => x.GetPublicClassification()).Returns(ClassificationModels.GetPublicClassification());
            _releasabilityEditorModelBuilder = ReleasabilityEditorModelBuilderMocker.GetMockedBuilder();
            _classificationEditorModelBuilder = ClassificationEditorModelBuilderMocker.GetMockedBuilder();
        }

        /// <summary>
        /// Ensures that providing null to the partial view factory throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void UpdateDocumentPartialViewFactory_GivenUnitOfWorkNull_ThrowsArgumentNullException()
        {
            try
            {
                var factory = new UpdateDocumentPartialViewFactory(null, MockObject.Get<User>(), _classificationService.Object, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing null to the partial view factory throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void UpdateDocumentPartialViewFactory_GivenUserNull_ThrowsArgumentNullException()
        {
            try
            {
                var factory = new UpdateDocumentPartialViewFactory(MockObject.Get<UnitOfWork>(), null, _classificationService.Object, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("currentUser", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing null to the <see cref="UpdateDocumentPartialViewFactory.GetViewForDocument(Document)"/>
        /// throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetViewForDocument_GivenNull_ThrowsArgumentNullException()
        {
            var factory = new UpdateDocumentPartialViewFactory(_unitOfWork.Object, _user, _classificationService.Object, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            try
            {
                factory.GetViewForDocument(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("document", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a <see cref="ChangeProposal"/> to the
        /// <see cref="UpdateDocumentPartialViewFactory.GetViewForDocument(Document)"/> method
        /// returns the correct view.
        /// </summary>
        [TestMethod]
        public void GetViewForDocument_GivenChangeProposal_ReturnsUpdateChangeProposalPartialView()
        {
            const string partialViewName = "_UpdateChangeProposalMetadata.cshtml";

            var factory = new UpdateDocumentPartialViewFactory(_unitOfWork.Object, _user, _classificationService.Object,  _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            var view = factory.GetViewForDocument(changeProposal);

            Assert.IsTrue(view.ViewName.Contains(partialViewName));
        }

        /// <summary>
        /// Ensures that providing a <see cref="ChangeProposal"/> to the
        /// <see cref="UpdateDocumentPartialViewFactory.GetViewForDocument(Document)"/> method
        /// returns a <see cref="UpdateChangeProposalDetailsViewModel"/>.
        /// </summary>
        [TestMethod]
        public void GetViewForDocument_GivenChangeProposal_ReturnsChangeProposalModel()
        {
            var factory = new UpdateDocumentPartialViewFactory(_unitOfWork.Object, _user, _classificationService.Object, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            var view = factory.GetViewForDocument(changeProposal);

            Assert.IsTrue(view.Model is UpdateChangeProposalDetailsViewModel);
        }
    }
}
