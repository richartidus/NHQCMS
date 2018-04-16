using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.Tests.MockModels;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Unit tests for <see cref="NotificationController"/>.
    /// </summary>
    [TestClass]
    public class NotificationControllerTests
    {
        /// <summary>
        /// Ensure <see cref="NotificationController.DeleteNotifications"/> throws if the current <see cref="User"/>
        /// is attempting to delete a <see cref="Notification"/> for a different <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void DeleteNotifications_NotificationNotForCurrentUser_Throws()
        {
            // Create notification that is not for the current user and add to repository.
            var notificationNotForCurrentUser = NotificationModels.GetValidNotification();
            notificationNotForCurrentUser.User = UserModels.GetValidUser(99999, new List<Account>());
            var notificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { notificationNotForCurrentUser });

            // Create Unit of Work using mock repository and create controller.
            var mockUnitOfWork = GetUnitOfWorkMockWithSamples();
            mockUnitOfWork.RegisterMockRepository(notificationRepository.Object);

            // Create a notification service.
            var mockNotificationService = NotificationServiceModels.GetMockNotificationService(mockUnitOfWork);

            // Create the controller to be used.
            var notificationController = GetNotificationControllerWithMocks(mockUnitOfWork, mockNotificationService);

            try
            {
                notificationController.DeleteNotifications(new List<int>() { notificationNotForCurrentUser.Id });
                Assert.Fail($"{nameof(NotificationPermissionException)} not thrown.");
            }
            catch (NotificationPermissionException exception)
            {
                Assert.AreEqual(notificationNotForCurrentUser.Id, exception.Notification.Id);
                Assert.AreEqual(UserModels.GetValidUser(), exception.User);
            }
        }

        /// <summary>
        /// Ensures that providing <see cref="Notification"/> entities for the user
        /// calls the <see cref="INotificationService.Delete(Notification)"/> method.
        /// </summary>
        [TestMethod]
        public void DeleteNotifications_NotificationsForCurrentUser_DeletesNotification()
        {
            // Create notification that is for the current user and add to repository.
            var notificationForUser = NotificationModels.GetValidNotification();
            notificationForUser.User = UserModels.GetValidUser();
            var notificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { notificationForUser });

            // Create Unit of Work using mock repository and create controller.
            var mockUnitOfWork = GetUnitOfWorkMockWithSamples();
            mockUnitOfWork.RegisterMockRepository(notificationRepository.Object);

            // Create a notification service.
            var mockNotificationService = NotificationServiceModels.GetMockNotificationService(mockUnitOfWork);

            // Create the controller to be used.
            var notificationController = GetNotificationControllerWithMocks(mockUnitOfWork, mockNotificationService);

            // Attempt to delete the notifications
            notificationController.DeleteNotifications(new List<int>() { notificationForUser.Id });

            // Verify that the notification was deleted.
            mockNotificationService.Verify(service => service.Delete(notificationForUser));
        }

        /// <summary>
        /// Ensure that upon deletion of <see cref="Notification"/> a feedback message is provided.
        /// </summary>
        [TestMethod]
        public void DeleteNotifications_NotificationsForCurrentUser_GivesFeedback()
        {
            // Create notification that is for the current user and add to repository.
            var notificationForUser = NotificationModels.GetValidNotification();
            notificationForUser.User = UserModels.GetValidUser();
            var notificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { notificationForUser });

            // Create Unit of Work using mock repository and create controller.
            var mockUnitOfWork = GetUnitOfWorkMockWithSamples();
            mockUnitOfWork.RegisterMockRepository(notificationRepository.Object);

            // Create a notification service.
            var mockNotificationService = NotificationServiceModels.GetMockNotificationService(mockUnitOfWork);

            // Create the controller to be used.
            var notificationController = GetNotificationControllerWithMocks(mockUnitOfWork, mockNotificationService);

            // Attempt to delete the notifications
            notificationController.DeleteNotifications(new List<int>() { notificationForUser.Id });

            // Assert that a success feedback message was provided.
            Assert.IsTrue(notificationController.TempData.ContainsKey("Message"));
            Assert.IsNotNull(notificationController.TempData["Message"]);
            Assert.IsInstanceOfType(notificationController.TempData["Message"], typeof(ProcessViewModelMessage));
            var message = notificationController.TempData["Message"] as ProcessViewModelMessage;
            Assert.IsTrue(message.MessageType == MessageType.Success);
        }

        /// <summary>
        /// Creates a <see cref="NotificationController"/> with mocked services and user.
        /// </summary>
        /// <param name="mockUnitOfWork">Unit of Work to use in the controller.</param>
        /// <param name="mockNotificationService">Mock notification service for use in the controller.</param>
        /// <returns>Prepared controller.</returns>
        private static NotificationController GetNotificationControllerWithMocks(IMock<UnitOfWork> mockUnitOfWork, IMock<INotificationService> mockNotificationService)
        {
            // These services are required but not tested, so just use generic mocks.
            var mockLogger = new Mock<ILogger>();

            // Created controller using above mocks.
            var notificationController = new NotificationController(
                mockLogger.Object,
                mockUnitOfWork.Object,
                mockNotificationService.Object);

            // Mock the User identity so calls to GetCurrentUser return a user.
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref notificationController);

            return notificationController;
        }

        /// <summary>
        /// Create a <see cref="Mock{UnitOfWork}"/> containing samples used by the <see cref="NotificationController"/>.
        /// </summary>
        /// <returns><see cref="Mock"/> of <see cref="UnitOfWork"/>.</returns>
        private static Mock<UnitOfWork> GetUnitOfWorkMockWithSamples()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNotificationSetup().Object);

            return mockUnitOfWork;
        }
    }
}
