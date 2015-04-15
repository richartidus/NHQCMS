using Nato.Cms.Common.Mail;
using System;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Helpers for working with notifications.
    /// </summary>
    public class NotificationService
    {
        private readonly GenericRepository<Notification> m_notificationRepository;
        private readonly IMailHandler m_mailHandler;
        private readonly IUrlService m_urlService;

        public NotificationService(GenericRepository<Notification> notificationRepository, IMailHandler mailHandler, IUrlService urlService)
        {
            m_notificationRepository = notificationRepository;
            m_mailHandler = mailHandler;
            m_urlService = urlService;
        }

        /// <summary>
        /// Creates a new notification. Also sends an email if the category is Action.
        /// </summary>
        /// <param name="user">The user the notification will appear for.</param>
        /// <param name="category">The category the notification belongs to.</param>
        /// <param name="message">The content of the notification.</param>
        /// <param name="controller">The controller the notification is related to. Used in links.</param>
        /// <param name="action">The action the notification is related to. Used in links.</param>
        public void CreateNotification(User user, Notification.Categories category, string message, string controller = null, string action = null, int? actionId = null)
        {
            var notification = new Notification
            {
                Time = DateTime.Now,
                User = user,
                Message = message,
                Action = action,
                Controller = controller,
                Category = category,
                ActionId = actionId
            };

            m_notificationRepository.Save(notification);
            SendNotificationEmail(notification);
        }

        /// <summary>
        /// Sends an email about a notification to the user the notification is for.
        /// </summary>
        /// <param name="notification">The notification to email.</param>
        private void SendNotificationEmail(Notification notification)
        {
            var email = m_mailHandler.NewMailMessageFromSystem(notification.User.Email, notification.User.AdditionalEmail);
            email.Subject = "New CMS Notification";
            email.Body = notification.Message
                         + Environment.NewLine + Environment.NewLine
                         + "Use the following link to open this notification in the CMS:  "
                         + m_urlService.GetAbsoluteUrl("Notification", "Open", new { id = notification.Id });

            m_mailHandler.SendMessage(email);
        }
    }
}
