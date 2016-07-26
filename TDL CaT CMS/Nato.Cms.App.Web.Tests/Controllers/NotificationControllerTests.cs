using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Notifications;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UrlService;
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
        /// Ensure <see cref="NotificationController.Delete(int)"/> throws if the current <see cref="User"/>
        /// is attempting to delete a <see cref="Notification"/> for a different <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void DeleteGet_NotificationNotForCurrentUser_Throws()
        {
            // Create notification that is not for the current user and add to repository.
            var notificationNotForCurrentUser = NotificationModels.GetValidNotification();
            notificationNotForCurrentUser.User = UserModels.GetValidUser(99999, new List<Account>());
            var notificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { notificationNotForCurrentUser });

            // Create Unit of Work using mock repository and create controller.
            var mockUnitOfWork = GetUnitOfWorkMockWithSamples();
            mockUnitOfWork.RegisterMockRepository(notificationRepository.Object);
            var notificationController = GetNotificationControllerWithMocks(mockUnitOfWork);

            try
            {
                notificationController.Delete(NotificationModels.GetValidNotification().Id);
                Assert.Fail($"{nameof(NotificationPermissionException)} not thrown.");
            }
            catch (NotificationPermissionException exception)
            {
                Assert.AreEqual(notificationNotForCurrentUser, exception.Notification);
                Assert.AreEqual(UserModels.GetValidUser(), exception.User);
            }
        }

        /// <summary>
        /// Ensure <see cref="NotificationController.Delete(DeleteNotificationViewModel)"/> throws if the current <see cref="User"/>
        /// is attempting to delete a <see cref="Notification"/> for a different <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void DeletePost_NotificationNotForCurrentUser_Throws()
        {
            // Create notification that is not for the current user and add to repository.
            var notificationNotForCurrentUser = NotificationModels.GetValidNotification();
            notificationNotForCurrentUser.User = UserModels.GetValidUser(99999, new List<Account>());
            var notificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Notification>, Notification>(
                new[] { notificationNotForCurrentUser });

            // Create Unit of Work using mock repository and create controller.
            var mockUnitOfWork = GetUnitOfWorkMockWithSamples();
            mockUnitOfWork.RegisterMockRepository(notificationRepository.Object);
            var notificationController = GetNotificationControllerWithMocks(mockUnitOfWork);

            try
            {
                notificationController.Delete(new DeleteNotificationViewModel(NotificationModels.GetValidNotification()));
                Assert.Fail($"{nameof(NotificationPermissionException)} not thrown.");
            }
            catch (NotificationPermissionException exception)
            {
                Assert.AreEqual(notificationNotForCurrentUser, exception.Notification);
                Assert.AreEqual(UserModels.GetValidUser(), exception.User);
            }
        }

        /// <summary>
        /// Creates a <see cref="NotificationController"/> with mocked services and user.
        /// </summary>
        /// <param name="mockUnitOfWork">Unit of Work to use in the controller.</param>
        /// <returns>Prepared controller.</returns>
        private static NotificationController GetNotificationControllerWithMocks(IMock<UnitOfWork> mockUnitOfWork)
        {
            // These services are required but not tested, so just use generic mocks.
            var mockLogger = new Mock<ILogger>();
            var mockMailHandler = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            // Created controller using above mocks.
            var notificationController = new NotificationController(
                mockLogger.Object,
                mockUnitOfWork.Object,
                mockMailHandler.Object,
                mockUrlService.Object);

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
