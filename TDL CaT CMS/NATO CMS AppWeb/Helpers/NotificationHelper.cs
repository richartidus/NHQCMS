using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common.Mail;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helpers for working with notifications.
    /// </summary>
    public static class NotificationHelper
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
        public static void CreateNotification(INotificationRepository repository, IMailHandler mailHandler, SystemUser user,
            Notification.Categories category, string message, string controller = null, string action = null)
        {
            var notification = new Notification
            {
                Time = DateTime.Now,
                User = user.CmsUser,
                Message = message,
                Action = action,
                Controller = controller,
                Category = category
            };

            repository.Save(notification);
            SendNotificationEmail(notification, mailHandler);
        }

        /// <summary>
        /// Sends an email about a notification to the user the notification is for.
        /// </summary>
        /// <param name="notification">The notification to email.</param>
        /// <param name="mailHandler">Mail handler to use to send notification messages.</param>
        private static void SendNotificationEmail(Notification notification, IMailHandler mailHandler)
        {
            var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var absoluteUrl = urlHelper.Action("Open", "Notification", new { id = notification.Id }, "https");

            var email = mailHandler.NewMailMessageFromSystem(notification.User.Email, notification.User.AdditionalEmail);
            email.Subject = "New CMS Notification";
            email.Body = notification.Message
                         + Environment.NewLine + Environment.NewLine
                         + "Use the following link to open this notification in the CMS:  "
                         + absoluteUrl;

            mailHandler.SendMessage(email);
        }
    }
}