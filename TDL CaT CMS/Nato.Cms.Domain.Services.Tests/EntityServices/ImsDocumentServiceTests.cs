using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Test cases for <see cref="ImsDocumentService"/>.
    /// </summary>
    [TestClass]
    public class ImsDocumentServiceTests
    {
        /// <summary>
        /// Mock unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="ImsDocument"/> entities.
        /// </summary>
        private Mock<GenericRepository<ImsDocument>> _mockImsDocumentRepo;

        /// <summary>
        /// List of <see cref="ImsDocument"/>s to return for the Mock repo.
        /// </summary>
        private List<ImsDocument> _documents;

        /// <summary>
        /// service to test.
        /// </summary>
        private Mock<NotificationService> _notificationService;

        /// <summary>
        /// Service for use in tests.
        /// </summary>
        private Mock<IDocumentActionCommentService> _documentActionCommentService;

        /// <summary>
        /// Mock validator for use in tests.
        /// </summary>
        private Mock<DeleteUserDocumentOriginatorValidator> _mockDocumentOriginatorValidator;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _documents = new List<ImsDocument>();

            for (int i = 0; i < 3; i++)
            {
                var document = DocumentModels.GetValidImsmDocument();
                document.ActionOfficers = new List<User>();
                document.ActionOfficers.Add(UserModels.GetValidUserWithAccount());
                document.ActionOfficers.Add(UserModels.GetValidUserWithAccount());
                document.ActionOfficers.Add(UserModels.GetValidUserWithAccount());
                _documents.Add(document);
            }

            var mockMailHandler = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            _mockImsDocumentRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<ImsDocument>, ImsDocument>(_documents);
            _mockUnitOfWork.RegisterMockRepository(_mockImsDocumentRepo.Object);

            _notificationService = new Mock<NotificationService>(_mockUnitOfWork.Object, mockMailHandler.Object, mockUrlService.Object);

            _documentActionCommentService = new Mock<IDocumentActionCommentService>();
            _mockDocumentOriginatorValidator = new Mock<DeleteUserDocumentOriginatorValidator>(new Mock<UnitOfWork>().Object, new Mock<IPermissionChecker>().Object);
        }

        /// <summary>
        /// Ensures that when given a null <see cref="UnitOfWork"/>, it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsDocumentService(null, _notificationService.Object, _documentActionCommentService.Object, _mockDocumentOriginatorValidator.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null <see cref="NotificationService"/> it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceService_GivenNullNotificationService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsDocumentService(_mockUnitOfWork.Object, null, _documentActionCommentService.Object, _mockDocumentOriginatorValidator.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("notificationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null <see cref="IDocumentActionCommentService"/> it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceService_GivenNullDocumentActionCommentService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsDocumentService(_mockUnitOfWork.Object, _notificationService.Object, null, _mockDocumentOriginatorValidator.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentActionCommentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null <see cref="DeleteUserDocumentOriginatorValidator"/> it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstanceService_GivenNullDeleteUserDocumentOriginatorValidator_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsDocumentService(_mockUnitOfWork.Object, _notificationService.Object, _documentActionCommentService.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserDocumentOriginatorValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given null, it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void NotifyActionOfficers_GivenNullDocuments_ThrowsArgumentNullException()
        {
            var service = new ImsDocumentService(_mockUnitOfWork.Object, _notificationService.Object, _documentActionCommentService.Object, _mockDocumentOriginatorValidator.Object);
            try
            {
                service.NotifyActionOfficers(null);
                Assert.Fail($"{nameof(ArgumentNullException)}, not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documents", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling this method and given valid parameters. It Save the documents with ActionOfficersNotified set to true.
        /// </summary>
        [TestMethod]
        public void NotifyActionOfficers_GivenValidDocuments_SavesDocuments()
        {
            // If _documents has more or less than 3 elements, this test will break.
            var service = new Mock<ImsDocumentService>(_mockUnitOfWork.Object, _notificationService.Object, _documentActionCommentService.Object, _mockDocumentOriginatorValidator.Object);
            service.Object.NotifyActionOfficers(_documents);
            service.Verify(x => x.Save(It.IsAny<ImsDocument>()), Times.Exactly(3), "The documents were not saved.");
        }

        /// <summary>
        /// Ensures that when calling AssignNewDocumentOriginatorUser, it assigns the given user to the given document.
        /// </summary>
        [TestMethod]
        public void AssignNewDocumentOriginatorUser_GivenUserAndDocument_AssignsTheGivenUserToTheDocumentAsTheOriginator()
        {
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var mockUserRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User> {
                    UserModels.GetValidUserWithAccount(1),
                    UserModels.GetValidUserWithAccount(2),
                    UserModels.GetValidUserWithAccount(3),
                    UserModels.GetValidUserWithAccount(4),
                    UserModels.GetValidUserWithAccount(5),
                    UserModels.GetValidUserWithAccount(6)
                });
            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);
            var validator = new DeleteUserDocumentOriginatorValidator(mockUnitOfWork.Object, GetPermissionChecker());
            var service = new Mock<ImsDocumentService>(_mockUnitOfWork.Object, _notificationService.Object, _documentActionCommentService.Object, validator);
            var branch = new Branch()
            {
                Name = "2CB",
                BranchHead = UserModels.GetValidUserWithAccount(400)
            };

            var newUserToAssignToDocument = UserModels.GetValidUserWithAccount();
            var owner = newUserToAssignToDocument.GetUserOwner();
            var document = new Nhqc3sDocument(
                branch,
                5,
                2018,
                GroupModels.GetValidCapabilityTeamGroup(),
                UserModels.GetValidUserWithAccount(200),
                "NHQC3SDOC",
                UserModels.GetValidUserWithAccount().GetUserOwner(),
                DocumentTypeModels.GetValidImsDocumentType());

            service.CallBase = true;

            service.Object.AssignNewDocumentOriginatorUser(document, newUserToAssignToDocument);

            document.AssignNewOriginatorUser(newUserToAssignToDocument);
            service.Verify(s => s.Save(document), Times.Once, "Save was not called with the new user assigned to the document.");
        }

        /// <summary>
        /// Method for getting a permission checker for use in tests.
        /// </summary>
        /// <returns>A permission checker for use in tests.</returns>
        private PermissionChecker GetPermissionChecker()
        {
            var mockGlobalPermissionRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<GlobalPermission>, GlobalPermission>(
                new List<GlobalPermission> {
                    GlobalPermissionModels.GetGlobalPermission(Permission.CheckOutInDgwmDraft, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.CreateDgwmDocument, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.NewDgwmDocumentRevision, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewDgwmDraft, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewPublishedDgwmDocumentMetadata, PermissionRole.GroupManager),
                    GlobalPermissionModels.GetGlobalPermission(Permission.ViewPublishedDgwmDocumentRevision, PermissionRole.GroupManager)
                });

            var mockAccountPermissionRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<AccountPermission>, AccountPermission>(
                new List<AccountPermission> {
                    AccountPermissionModels.GetAccountPermission(Permission.CheckOutInDgwmDraft),
                    AccountPermissionModels.GetAccountPermission(Permission.CreateDgwmDocument),
                    AccountPermissionModels.GetAccountPermission(Permission.NewDgwmDocumentRevision),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewDgwmDraft),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewPublishedDgwmDocumentMetadata),
                    AccountPermissionModels.GetAccountPermission(Permission.ViewPublishedDgwmDocumentRevision)
                });

            return new PermissionChecker(mockGlobalPermissionRepo.Object, mockAccountPermissionRepo.Object);
        }
    }
}
