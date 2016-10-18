using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Tests for the <see cref="ChangeProposalMetadataUpdateService"/>.
    /// </summary>
    [TestClass]
    public class ChangeProposalMetadataUpdateServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Mock Document Revision Service for use in tests.
        /// </summary>
        private Mock<IDocumentRevisionService> _documentRevisionService;

        /// <summary>
        /// Permission checker for use in tests.
        /// </summary>
        private Mock<IPermissionChecker> _permissionChecker;

        /// <summary>
        /// Set up the testing enviornment at the start of each test.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var configurationItemsRepo = UnitOfWorkMocker.MockConfigItemSetup();
            var changeProposalRepo = UnitOfWorkMocker.MockChangeProposalSetup();
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _unitOfWork.RegisterMockRepository(configurationItemsRepo.Object);
            _unitOfWork.RegisterMockRepository(changeProposalRepo.Object);

            _documentRevisionService = new Mock<IDocumentRevisionService>();
            _documentRevisionService.Setup(service => service.DraftCheckedOut(It.IsAny<Revision>()))
                .Returns(false);
            _documentRevisionService.Setup(service => service.DraftFileStream(It.IsAny<Revision>(), It.IsAny<User>()))
                .Returns(new Mock<Stream>().Object);
            _documentRevisionService.Setup(service => service.DraftCheckedOutTo(It.IsAny<Revision>()))
                .Returns(UserModels.GetValidUser());
            _documentRevisionService.Setup(service => service.DraftExists(It.IsAny<Revision>()))
                .Returns(true);

            _permissionChecker = new Mock<IPermissionChecker>();
            _permissionChecker.Setup(checker => checker.HasPermission(It.IsAny<Account>(), It.IsAny<Permission>()))
                .Returns(true);
        }

        /// <summary>
        /// Ensures that providing a null <see cref="UnitOfWork"/> to the constructor throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ChangeProposalMetadataUpdateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                    null,
                    MockObject.Get<IDocumentRevisionService>(),
                    MockObject.Get<IPermissionChecker>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="IDocumentRevisionService"/> to the constructor
        /// throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ChangeProposalMetadataUpdateService_GivenNullDocumentRevisionService_ThrowsArgumentNullException()
        {
            try
            {
                var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                    MockObject.Get<UnitOfWork>(),
                    null,
                    MockObject.Get<IPermissionChecker>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("documentRevisionService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="IPermissionChecker"/> to the constructor
        /// throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void ChangeProposalMetadataUpdateService_GivenNullPermissionChecker_ThrowsArgumentNullException()
        {
            try
            {
                var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                    MockObject.Get<UnitOfWork>(),
                    MockObject.Get<IDocumentRevisionService>(),
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("permissionChecker", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="UpdateMetadataPermissionException"/> is thrown when a <see cref="ChangeProposal"/> metadata modification
        /// is attempt, whilst not having a draft <see cref="Revision"/>.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenChangeProposalWithoutDraftRevision_UpdateMetadataPermissionException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);
            var changeProposal = new Mock<ChangeProposal>();
            var revision = RevisionModels.GetValidRevision();
            changeProposal.Setup(document => document.Revisions).Returns(new List<Revision>() { revision });
            changeProposal.Setup(document => document.ConfigurationItem).Returns(ConfigurationItemModels.GetValidConfigurationItem());
            changeProposal.Setup(document => document.SubmittedTo()).Returns(revision.Meeting.Group);
            changeProposal.Setup(document => document.Originator).Returns(NationModels.GetValidNation());

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal.Object, UserModels.GetValidUser());
                Assert.Fail($"{nameof(UpdateMetadataPermissionException)} not thrown.");
            }
            catch (UpdateMetadataPermissionException)
            {
                // Expected, test pass!
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="ChangeProposal"/> metadata modification is attempted,
        /// whilst the selected <see cref="ConfigurationItem"/> is not of the same <see cref="Group"/> at the <see cref="ChangeProposal"/>.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenConfigurationItemForDifferentGroup_ThrowsModelInvalidException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            var invalidConfigurationItem = ConfigurationItemModels.GetValidConfigurationItem(1000);
            invalidConfigurationItem.Group = new Group("Example Group", 1000);
            changeProposal.ChangeConfigurationItem(invalidConfigurationItem, "EXAMPLE-DOC-NUMBER");

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("ConfigurationItem"));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="ChangeProposal"/> metadata
        /// modification is attempted, whilst the selected <see cref="ConfigurationItemEdition"/> is not included within
        /// the list of <see cref="ConfigurationItem"/> editions.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenInvalidConfigurationItemEdition_ThrowsModelInvalidException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);

            // Configuration Item has no editions.
            var changeProposal = DocumentModels.GetValidChangeProposal();
            var configurationItemEdition = new ConfigurationItemEdition("Example Configuration Item Edition");
            changeProposal.EditionIncorporatedIn = configurationItemEdition;

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("EditionIncorporatedIn"));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="ChangeProposal"/> metadata
        /// modification is attempted, whilst the <see cref="ChangeProposal.NatoEffectiveDate"/> is set, and the
        /// <see cref="ChangeProposal.CoordinatedImplementationRequired"/> is set to false.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenNedNoCir_ThrowsModelInvalidException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);

            var changeProposal = DocumentModels.GetValidChangeProposal();
            changeProposal.NatoEffectiveDate = DateTime.UtcNow;
            changeProposal.CoordinatedImplementationRequired = false;

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("NatoEffectiveDate"));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown when a <see cref="ChangeProposal"/> metadata
        /// modification is attempted, whilst the <see cref="ChangeProposal.CoordinatedImplementationRequired"/> is set to true,
        /// but the <see cref="ChangeProposal.NatoEffectiveDate"/> is null.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenCirNoNed_ThrowsModelInvalidException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);

            var changeProposal = DocumentModels.GetValidChangeProposal();
            changeProposal.NatoEffectiveDate = null;
            changeProposal.CoordinatedImplementationRequired = true;

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("NatoEffectiveDate"));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="UpdateMetadataPermissionException"/> is thrown when the user
        /// cannot edit the metadata of a document.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenCannotEditMetadata_ThrowsUpdateMetadataPermissionException()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);

            var changeProposal = DocumentModels.GetValidChangeProposal();
            _permissionChecker.Setup(service => service.HasPermission(It.IsAny<Account>(), It.IsAny<Permission>()))
                .Returns(false);

            try
            {
                metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
                Assert.Fail($"{nameof(UpdateMetadataPermissionException)} not thrown.");
            }
            catch (UpdateMetadataPermissionException)
            {
                // Exception thrown, test passed.
            }
        }

        /// <summary>
        /// Ensures that providing a valid <see cref="ChangeProposal"/> to the
        /// <see cref="ChangeProposalMetadataUpdateService.UpdateMetadata(ChangeProposal, User)"/> method
        /// checks out the document, and checks it back in.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenValidChangeProposal_ChecksOutAndInDocument()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);
            _documentRevisionService.Setup(service => service.DraftCheckedOut(It.IsAny<Revision>())).Returns(false);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            changeProposal.ConfigurationItem.Group = changeProposal.SubmittedTo();
            var revisionToUpdate = changeProposal.GetUnpublishedRevision();
            revisionToUpdate.DraftFile = FileModels.GetValidFile();

            metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());

            _documentRevisionService.Verify(service => service.DraftCheckOut(It.IsAny<Revision>(), UserModels.GetValidUser()), Times.Once);
            _documentRevisionService.Verify(
                service => service.DraftCheckIn(
                It.IsAny<Revision>(),
                It.IsAny<Stream>(),
                It.IsAny<FileType>(),
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Ensures that when checking the document back in, the CMS properties are taken as priority.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenValidChangeProposal_EnforcesCmsPriority()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);
            _documentRevisionService.Setup(service => service.DraftCheckedOut(It.IsAny<Revision>())).Returns(false);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            changeProposal.ConfigurationItem.Group = changeProposal.SubmittedTo();
            var revisionToUpdate = changeProposal.GetUnpublishedRevision();
            revisionToUpdate.DraftFile = FileModels.GetValidFile();

            metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());
            _documentRevisionService.Verify(
               service => service.DraftCheckIn(
               It.IsAny<Revision>(),
               It.IsAny<Stream>(),
               It.IsAny<FileType>(),
               It.IsAny<User>(),
               It.IsAny<string>(),
               true), Times.Once);
        }

        /// <summary>
        /// Ensures that providing a valid <see cref="ChangeProposal"/> with only one revision renames the file.
        /// </summary>
        [TestMethod]
        public void UpdateMetadata_GivenValidChangeProposalWithOneRevision_RenamesFile()
        {
            var metadataUpdateService = new ChangeProposalMetadataUpdateService(
                _unitOfWork.Object, _documentRevisionService.Object, _permissionChecker.Object);
            _documentRevisionService.Setup(service => service.DraftCheckedOut(It.IsAny<Revision>())).Returns(false);
            var changeProposal = DocumentModels.GetValidChangeProposal();
            changeProposal.ConfigurationItem.Group = changeProposal.SubmittedTo();
            var revisionToUpdate = changeProposal.GetUnpublishedRevision();
            revisionToUpdate.DraftFile = FileModels.GetValidFile();

            metadataUpdateService.UpdateMetadata(changeProposal, UserModels.GetValidUser());

            _documentRevisionService.Verify(service => service.UpdateRevisionFileName(It.IsAny<Revision>(), It.IsAny<User>()), Times.Once);
        }
    }
}
