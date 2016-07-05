using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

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
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckedOut(Document, User)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckedOut_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var user = UserModels.GetValidUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                "Draft document '{0}' has been checked out by {1} {2}.",
                document.DocumentNumber,
                user.FirstName,
                user.LastName);

            notificationService.NotifyDraftCheckedOut(document, user);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckOutDiscarded(Document, User)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckOutDiscarded_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var user = UserModels.GetValidUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                "The check out on draft document '{0}' has been discarded by {1} {2}.",
                document.DocumentNumber,
                user.FirstName,
                user.LastName);

            notificationService.NotifyDraftCheckOutDiscarded(document, user);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftCheckedIn(Document, User)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftCheckedIn_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var user = UserModels.GetValidUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                "Draft document '{0}' has been checked in by {1} {2}.",
                document.DocumentNumber,
                user.FirstName,
                user.LastName);

            notificationService.NotifyDraftCheckedIn(document, user);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage));
        }

        /// <summary>
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftPublishRequest(Document, User)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftPublishRequest_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var document = NewDocument();
            var user = UserModels.GetValidUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                "{1} {2} has requested that draft document '{0}' should be published.",
                document.DocumentNumber,
                user.FirstName,
                user.LastName);

            notificationService.NotifyDraftPublishRequest(document, user);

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
        /// Ensure that the email body uses the Document Number for reference when the <see cref="NotificationService.NotifyDraftRejection(Document, User, string)"/>
        /// method is called.
        /// </summary>
        [TestMethod]
        public void NotifyDraftRejection_GivenDocument_EmailContainsTheDocumentNumber()
        {
            var reason = "There was a spelling mistake";
            var document = NewDocument();
            var user = UserModels.GetValidUser();
            var notificationService = NewNotificationServiceForDocumentStatusChanging();
            var expectedMessage = string.Format(
                        "{1} {2} has rejected the request to publish the draft document '{0}'. The reason was:" +
                        Environment.NewLine + "{3}",
                        document.DocumentNumber,
                        user.FirstName,
                        user.LastName,
                        reason);

            notificationService.NotifyDraftRejection(document, user, reason);

            Assert.IsTrue(_sentMessage.Body.Contains(expectedMessage.Trim()));
        }

        /// <summary>
        /// Ensures <see cref="NotificationService.DeleteAllNotifications"/> throws if a null
        /// <see cref="User"/> is provided.
        /// </summary>
        [TestMethod]
        public void DeleteAllNotifications_NullUser_Throws()
        {
            var notificationService = GetNotificationServiceWithMocks();

            try
            {
                notificationService.DeleteAllNotifications(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure <see cref="NotificationService.DeleteAllNotifications"/> deletes all notifications
        /// for the passed user.
        /// </summary>
        [TestMethod]
        public void DeleteAllNotifications_UserWithNotifications_DeletesNotifications()
        {
            // Create a user which has notifications to delete.
            var userWithNotifications = UserModels.GetValidUser();
            userWithNotifications.Notifications = new List<Notification> { NotificationModels.GetValidNotification() };

            // Create the user repository and set-up a callback so we can make sure the user is saved.
            var mockUserRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new[] { userWithNotifications });
            var userPassedToSaveMethod = default(User);
            mockUserRepository
                .Setup(repository => repository.Save(It.IsAny<User>()))
                .Callback<User>(passedUser => userPassedToSaveMethod = passedUser);

            // Create unit of work and assign the repository to it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockUserRepository.Object);

            // Create notification service using unit of work.
            var notificationService = GetNotificationServiceWithMocks(mockUnitOfWork.Object);

            notificationService.DeleteAllNotifications(userWithNotifications);

            Assert.IsFalse(userPassedToSaveMethod.Notifications.Any());
        }

        /// <summary>
        /// Creates a <see cref="NotificationService"/> with mocked services.
        /// </summary>
        /// <param name="unitOfWork">
        /// <see cref="UnitOfWork"/> to use in the service.
        /// Setting to null will create repositories containing no data.
        /// </param>
        /// <returns>Created service.</returns>
        private static NotificationService GetNotificationServiceWithMocks(UnitOfWork unitOfWork = null)
        {
            if (unitOfWork == null)
            {
                unitOfWork = UnitOfWorkMocker.MockUnitOfWork().Object;
            }

            var mailHandler = new Mock<IMailHandler>().Object;
            var urlService = new Mock<IUrlService>().Object;

            return new NotificationService(unitOfWork, mailHandler, urlService);
        }

        /// <summary>
        /// Creates a test document for testing purposes.
        /// </summary>
        /// <returns>New test document.</returns>
        private Document NewDocument()
        {
            var document = new Paper("13232323232", DocumentOwnerModels.GetValidNatoBody(1), new PaperDocumentType("Test Type", false), 1);
            var meeting = new Meeting(1, new DateTime(1999, 2, 1), new DateTime(2000, 2, 3), GroupModels.GetValidCapabilityTeam());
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
            account.Role = Role.NatoHeadOfDelegation;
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
