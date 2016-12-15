using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Tests for the <see cref="CapabilityTeamDocumentPermissionService"/> class.
    /// </summary>
    [TestClass]
    public class BaseDocumentPermissionServiceTests
    {
        /// <summary>
        /// Permission checker for use in tests.
        /// </summary>
        private Mock<IPermissionChecker> _permissionChecker;

        /// <summary>
        /// Revision service for use in tests.
        /// </summary>
        private Mock<IDocumentRevisionService> _revisionService;

        /// <summary>
        /// Document for use in tests.
        /// </summary>
        private Mock<IDocument> _document;

        /// <summary>
        /// Initialize the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestIntialize()
        {
            _permissionChecker = new Mock<IPermissionChecker>();
            _revisionService = new Mock<IDocumentRevisionService>();
            _document = new Mock<IDocument>();

            _permissionChecker.Setup(checker => checker.HasPermission(It.IsAny<Account>(), It.IsAny<Permission>()))
                .Returns(true);

            _revisionService.Setup(service => service.DraftExists(It.IsAny<Revision>())).Returns(true);
            _revisionService.Setup(service => service.DraftCheckedOut(It.IsAny<Revision>())).Returns(false);

            _document.Setup(doc => doc.HasDraft).Returns(true);
            _document.Setup(doc => doc.SubmittedTo()).Returns(GroupModels.GetValidGroup());
            _document.Setup(doc => doc.Draft).Returns(RevisionModels.GetValidRevision());
            _document.Setup(doc => doc.Originator).Returns(NationModels.GetValidNation());
            _document.Setup(doc => doc.UserCanWorkWithDrafts(It.IsAny<User>())).Returns(true);
        }

        /// <summary>
        /// Ensures that if the provided <see cref="IDocument"/>'s file does not exist, then false is returned.
        /// </summary>
        [TestMethod]
        public void CanEditMetadata_GivenDocumentFileNotExist_ReturnsFalse()
        {
            var permissionService = new CapabilityTeamDocumentPermissionService(_permissionChecker.Object, _revisionService.Object, UserModels.GetValidUser());
           _revisionService.Setup(service => service.DraftExists(It.IsAny<Revision>())).Returns(false);

            var canEditMetadata = permissionService.CanEditMetadata(_document.Object);

            Assert.IsFalse(canEditMetadata);
        }

        /// <summary>
        /// Ensures that if the user does not have permission, then false is returned.
        /// </summary>
        [TestMethod]
        public void CanEditMetadata_GivenNoPermission_ReturnsFalse()
        {
            var permissionService = new CapabilityTeamDocumentPermissionService(_permissionChecker.Object, _revisionService.Object, UserModels.GetValidUser());
            _permissionChecker.Setup(checker => checker.HasPermission(It.IsAny<Account>(), It.IsAny<Permission>())).Returns(false);

            var canEditMetadata = permissionService.CanEditMetadata(_document.Object);

            Assert.IsFalse(canEditMetadata);
        }

        /// <summary>
        /// Ensures that if the document's draft is checked out, false is returned.
        /// </summary>
        [TestMethod]
        public void CanEditMetadata_GivenDraftCheckedOut_ReturnsFalse()
        {
            var permissionService = new CapabilityTeamDocumentPermissionService(_permissionChecker.Object, _revisionService.Object, UserModels.GetValidUser());
            _revisionService.Setup(revision => revision.DraftCheckedOut(It.IsAny<Revision>())).Returns(true);

            var canEditMetadata = permissionService.CanEditMetadata(_document.Object);

            Assert.IsFalse(canEditMetadata);
        }

        /// <summary>
        /// Ensures that if the user's participating entity is different to the document's originator, that false is returned.
        /// </summary>
        [TestMethod]
        public void CanEditMetadata_GivenDifferentParticipatingEntity_ReturnsFalse()
        {
            var user = UserModels.GetValidUser();
            user.Nationality = new Nation("Example Nationality", 1000);
            var permissionService = new CapabilityTeamDocumentPermissionService(_permissionChecker.Object, _revisionService.Object, user);

            var canEditMetadata = permissionService.CanEditMetadata(_document.Object);

            Assert.IsFalse(canEditMetadata);
        }

        /// <summary>
        /// Ensures that if all validation rules have been met, true is returned.
        /// </summary>
        [TestMethod]
        public void CanEditMetadata_GivenValidUser_ReturnsTrue()
        {
            var permissionService = new CapabilityTeamDocumentPermissionService(_permissionChecker.Object, _revisionService.Object, UserModels.GetValidUser());

            var canEditMetadata = permissionService.CanEditMetadata(_document.Object);

            Assert.IsTrue(canEditMetadata);
        }
    }
}
