using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using System;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Helpers for working with notifications.
    /// </summary>
    public static class NotificationService
    {
        /// <summary>
        /// Creates a new notification. Also sends an email if the category is Action.
        /// </summary>
        /// <param name="repository">The repository to store the notification in.</param>
        /// <param name="mailHandler">Mail handler to use to send notification messages.</param>
        /// <param name="user">The user the notification will appear for.</param>
        /// <param name="category">The category the notification belongs to.</param>
        /// <param name="message">The content of the notification.</param>
        /// <param name="controller">The controller the notification is related to. Used in links.</param>
        /// <param name="action">The action the notification is related to. Used in links.</param>
        public static void CreateNotification(INotificationRepository repository, IMailHandler mailHandler, IUrlService urlService, User user,
            Notification.Categories category, string message, string controller = null, string action = null)
        {
            var notification = new Notification
            {
                Time = DateTime.Now,
                User = user,
                Message = message,
                Action = action,
                Controller = controller,
                Category = category
            };

            repository.Save(notification);
            SendNotificationEmail(notification, urlService, mailHandler);
        }

        /// <summary>
        /// Sends an email about a notification to the user the notification is for.
        /// </summary>
        /// <param name="notification">The notification to email.</param>
        /// <param name="urlService">Service to get URLs.</param>
        /// <param name="mailHandler">Mail handler to use to send notification messages.</param>
        private static void SendNotificationEmail(Notification notification, IUrlService urlService, IMailHandler mailHandler)
        {
            var email = mailHandler.NewMailMessageFromSystem(notification.User.Email, notification.User.AdditionalEmail);
            email.Subject = "New CMS Notification";
            email.Body = notification.Message
                         + Environment.NewLine + Environment.NewLine
                         + "Use the following link to open this notification in the CMS:  "
                         + urlService.GetAbsoluteUrl("Notification", "Open", new { id = notification.Id });

            mailHandler.SendMessage(email);
        }
    }
}