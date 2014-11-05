using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helpers for working with notifications.
    /// </summary>
    public static class NotificationHelper
    {
        /// <summary>
        /// Creates a new notification.
        /// </summary>
        /// <param name="user">The user the notification will appear for.</param>
        /// <param name="message">The content of the notification.</param>
        /// <param name="controller">The controller the notification is related to. Used in links.</param>
        /// <param name="action">The action the notification is related to. Used in links.</param>
        /// <param name="sendEmail">Whether to email the user the notification is for.</param>
        public static void CreateNotification(INotificationRepository repository, User user, string message, string controller = null, string action = null,
            bool sendEmail = true)
        {
            var notification = new Notification
            {
                Time = DateTime.Now,
                User = user,
                Message = message,
                Action = action,
                Controller = controller
            };

            repository.Save(notification);

            if (sendEmail)
            {
                SendNotificationEmail(user.Email, message);
            }
        }

        private static void SendNotificationEmail(string recipient, string message)
        {
            var email = EmailHelper.NewMailMessageFromSystem(recipient);
            email.Subject = "New CMS Notification";
            email.Body = message;
            EmailHelper.SendMessage(email);
        }
    }
}