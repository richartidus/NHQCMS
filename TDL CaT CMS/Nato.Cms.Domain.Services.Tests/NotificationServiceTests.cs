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
                    document.GetLatestPublishedRevision().Meeting.Group.Name);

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
        /// Ensures <see cref="NotificationService.Delete"/> throws if a null <see cref="Notification"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Delete_NullNotification_Throws()
        {
            var notificationService = GetNotificationServiceWithMocks();

            try
            {
                notificationService.Delete(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("notification", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure <see cref="NotificationService.Delete"/> deletes a passed <see cref="Notification"/>.
        /// </summary>
        [TestMethod]
        public void Delete_ValidNotification_Deletes()
        {
            // Create a notification to delete and assign it to repository so we can Verify deletion later.
            var sampleNotification = NotificationModels.GetValidNotification();
            var mockNotificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { sampleNotification });

            // Create unit of work and assign the repository to it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockNotificationRepository.Object);

            // Create notification service and delete the notification.
            var notificationService = GetNotificationServiceWithMocks(mockUnitOfWork.Object);
            notificationService.Delete(sampleNotification);

            // Make sure the notification was passed to the repository for deletion.
            mockNotificationRepository.Verify(repository => repository.Delete(sampleNotification.Id));
        }

        /// <summary>
        /// Ensures <see cref="NotificationService.DeleteAllForUser"/> throws if a null
        /// <see cref="User"/> is provided.
        /// </summary>
        [TestMethod]
        public void DeleteAllForUser_NullUser_Throws()
        {
            var notificationService = GetNotificationServiceWithMocks();

            try
            {
                notificationService.DeleteAllForUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure <see cref="NotificationService.DeleteAllForUser"/> deletes all notifications
        /// for the passed user.
        /// </summary>
        [TestMethod]
        public void DeleteAllForUser_UserWithNotifications_DeletesNotifications()
        {
            // Create a notification to delete and assign to a user.
            var sampleNotification = NotificationModels.GetValidNotification();
            var userWithNotifications = UserModels.GetValidUser();
            userWithNotifications.Notifications = new[] { sampleNotification };

            // Create the notification repository so we can call Verify later on.
            var mockNotificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { sampleNotification });

            // Create unit of work and assign the repository to it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockNotificationRepository.Object);

            // Create notification service and delete the notification.
            var notificationService = GetNotificationServiceWithMocks(mockUnitOfWork.Object);
            notificationService.DeleteAllForUser(userWithNotifications);

            // Make sure the notification was passed to the repository for deletion.
            mockNotificationRepository.Verify(repository => repository.Delete(sampleNotification.Id));
        }

        /// <summary>
        /// Ensures <see cref="NotificationService.MarkAllAsReadForUser"/> throws if a null
        /// <see cref="User"/> is provided.
        /// </summary>
        [TestMethod]
        public void MarkAllAsReadForUser_NullUser_Throws()
        {
            var notificationService = GetNotificationServiceWithMocks();

            try
            {
                notificationService.MarkAllAsReadForUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NotificationService.MarkAllAsReadForUser"/> marks all unread
        /// <see cref="Notification"/> as read.
        /// </summary>
        [TestMethod]
        public void MarkAllAsReadForUser_HasUnread_SetsRead()
        {
            // Create an unread notification and assign to a user.
            var sampleNotification = NotificationModels.GetValidNotification();
            sampleNotification.Read = false;
            var userWithNotifications = UserModels.GetValidUser();
            userWithNotifications.Notifications = new[] { sampleNotification };

            // Create the notification repository so we can call Verify later on.
            var mockNotificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { sampleNotification });

            // Create unit of work and assign the repository to it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockNotificationRepository.Object);

            // Create notification service and delete the notification.
            var notificationService = GetNotificationServiceWithMocks(mockUnitOfWork.Object);
            notificationService.MarkAllAsReadForUser(userWithNotifications);

            // Make sure user has no unread notifications.
            Assert.IsFalse(userWithNotifications.Notifications.Any(notification => notification.Read == false));

            // Make sure the notification was passed to the repository.
            mockNotificationRepository.Verify(repository => repository.Save(sampleNotification));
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
            var document = new Paper("13232323232", DocumentOwnerModels.GetValidNatoBody(1), DocumentTypeModels.GetValidWorkingPaperDocumentType(), GroupModels.GetValidGroup(), 1);
            var meeting = new Meeting(1, new DateTime(1999, 2, 1), new DateTime(2000, 2, 3), GroupModels.GetValidGroup());
            document.NewRevision(meeting, new Classification("New Classification", 1), ReleasabilityModels.GetValidReleasability());
            document.Draft.SetToApproved(DateTime.UtcNow);
            document.NewRevision(meeting, new Classification("New Classification", 1), ReleasabilityModels.GetValidReleasability());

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
            account.Role = AccountRole.HeadOfDelegation;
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
