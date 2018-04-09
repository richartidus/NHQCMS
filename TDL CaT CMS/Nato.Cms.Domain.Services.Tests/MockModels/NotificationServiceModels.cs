using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services.Tests.MockModels
{
    /// <summary>
    /// Moick <see cref="INotificationService"/> models for use in tests.
    /// </summary>
    public class NotificationServiceModels
    {
        /// <summary>
        /// Constructs and returns a mock <see cref="NotificationService"/> for use in tests.
        /// </summary>
        /// <param name="unitOfWork">The mocked unit of work to construct the service with.</param>
        /// <returns>A Mock <see cref="NotificationService"/>.</returns>
        public static Mock<INotificationService> GetMockNotificationService(IMock<UnitOfWork> unitOfWork)
        {
            var mockMailHandler = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            var notificationService = new Mock<NotificationService>(unitOfWork.Object, mockMailHandler.Object, mockUrlService.Object);

            // This is needed for partial mocking. https://stackoverflow.com/questions/4769928/using-moq-to-mock-only-some-methods
            notificationService.CallBase = true;

            // Return as an interface as we may need to mock non-virtual concrete methods.
            return notificationService.As<INotificationService>();
        }
    }
}
