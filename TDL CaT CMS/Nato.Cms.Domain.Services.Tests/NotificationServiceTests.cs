using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Tests.MockModels;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using Nato.Cms.Domain.Repositories.Tests;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="NotificationService"/>.
    /// </summary>
    [TestClass]
    public class NotificationServiceTests
    {
        /// <summary>
        /// The message that was sent via a <see cref="IMailHandler"/>.
        /// </summary>
        private MailMessage _sentMessage;

        /// <summary>
        /// Gets mock Unit Of Work to simulate interactions with the database.
        /// </summary>
        public Mock<UnitOfWork> MockUnitOfWork { get; private set; }

        /// <summary>
        /// Ran before each test is executed.
        /// </summary>
        [TestInitialize]
        public void InitaliseTests()
        {
            MockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckedOut(Document, SystemUser)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckedOut_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var systemUser = SystemUserModels.GetValidSystemUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                "Draft document '{0}' has been checked out by {1} {2}.",
                document.DocumentNumber,
                systemUser.CmsUser.FirstName,
                systemUser.CmsUser.LastName);

            notificationService.NotifyDraftCheckedOut(document, systemUser);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckOutDiscarded(Document, SystemUser)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckOutDiscarded_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var systemUser = SystemUserModels.GetValidSystemUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                        "The check out on draft document '{0}' has been discarded by {1} {2}.",
                        document.DocumentNumber,
                        systemUser.CmsUser.FirstName,
                        systemUser.CmsUser.LastName);

            notificationService.NotifyDraftCheckOutDiscarded(document, systemUser);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckedIn(Document, SystemUser)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckedIn_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var systemUser = SystemUserModels.GetValidSystemUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                    "Draft document '{0}' has been checked in by {1} {2}.",
                    document.DocumentNumber,
                    systemUser.CmsUser.FirstName,
                    systemUser.CmsUser.LastName);

            notificationService.NotifyDraftCheckedIn(document, systemUser);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftPublishRequest(Document, SystemUser)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftPublishRequest_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var systemUser = SystemUserModels.GetValidSystemUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                        "{1} {2} has requested that draft document '{0}' should be published.",
                        document.DocumentNumber,
                        systemUser.CmsUser.FirstName,
                        systemUser.CmsUser.LastName);

            notificationService.NotifyDraftPublishRequest(document, systemUser);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage.Trim()));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftPublish(Document)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftPublish_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                    "{0} has published '{1}' to the {2} group.",
                    document.Originator.Name,
                    document.DocumentNumber,
                    document.GetLatestRevision().Meeting.Group.Name);

            notificationService.NotifyDraftPublish(document);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage.Trim()));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftRejection(Document, SystemUser, string)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftRejection_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var reason = "There was a spelling mistake";
            var document = NewDocument();
            var systemUser = SystemUserModels.GetValidSystemUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                        "{1} {2} has rejected the request to publish the draft document '{0}'. The reason was:" +
                        Environment.NewLine + "{3}",
                        document.DocumentNumber,
                        systemUser.CmsUser.FirstName,
                        systemUser.CmsUser.LastName,
                        reason);

            notificationService.NotifyDraftRejection(document, systemUser, reason);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage.Trim()));
        }

        /// <summary>
        /// Creates a test document for testing purposes.
        /// </summary>
        /// <returns>New test document.</returns>
        private Document NewDocument()
        {
            var document = new Paper("13232323232", DocumentOwnerModels.GetValidNatoBody(1), new PaperDocumentType("Test Type", false), 1);
            var meeting = new Meeting(1, new DateTime(1999, 2, 1), new DateTime(2000, 2, 3), GroupModels.GetValidGroup());
            document.NewRevision(meeting, new Classification("New Classification", false, 1), ReleasabilityModels.GetValidReleasability());
            document.Draft.SetToApproved(DateTime.UtcNow);
            document.NewRevision(meeting, new Classification("New Classification", false, 1), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Create a notification service for changing a <see cref="Document"/> entity's status.
        /// </summary>
        /// <returns>New notification service for changing a <see cref="Document"/> entity's status.</returns>
        private NotificationService NewNotificationServiceForDocumentStatusChanging()
        {
            var mockMailHandler = NewMockMailHandler();
            mockMailHandler
                .Setup(handler => handler.SendMessage(It.IsAny<MailMessage>()))
                .Callback<MailMessage>((message) => _sentMessage = message);

            var mockUrlService = new Mock<IUrlService>();
            var notificationService = new NotificationService(MockUnitOfWork.Object, mockMailHandler.Object, mockUrlService.Object);
            var account = AccountModels.GetValidAccount();
            account.Role = Models.Domain.Enums.Role.NatoHeadOfDelegation;
            var accounts = new List<Account>()
            {
                account
            };
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(accounts);
            MockUnitOfWork.RegisterMockRepository(userRepo.Object);

            return notificationService;
        }

        /// <summary>
        /// Create a new mock mail handler, with the <see cref="IMailHandler.NewMailMessageFromSystem(string, string)"/> mocked to return a default
        /// instance of the <see cref="MailMessage"/> class.
        /// </summary>
        /// <returns>New mock mail handler, with the <see cref="IMailHandler.NewMailMessageFromSystem(string, string)"/> mocked to return a default
        /// instance of the <see cref="MailMessage"/> class.</returns>
        private Mock<IMailHandler> NewMockMailHandler()
        {
            var mockMailHandler = new Mock<IMailHandler>();
            mockMailHandler.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(new MailMessage());

            return mockMailHandler;
        }
    }
}
