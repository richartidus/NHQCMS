using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Notification services are responsible for raising and sending notifications to the user
    /// </summary>
    public interface INotificationService : IBaseDbEntityService<Notification>
    {
        /// <summary>
        /// Sends notification to user
        /// </summary>
        /// <param name="user">User to send notification to</param>
        /// <param name="source">Group notification is from</param>
        /// <param name="category">Category of notification</param>
        /// <param name="message">Notification message</param>
        /// <param name="controller">Controller to send to</param>
        /// <param name="action">Controller action</param>
        /// <param name="actionId">Action id</param>
        void SendNotification(
            User user,
            Group source,
            Notification.Categories category,
            string message,
            string controller = null,
            string action = null,
            int? actionId = null);

        /// <summary>
        /// Sends notification to user
        /// </summary>
        /// <param name="user">User to send notification to</param>
        /// <param name="category">Category of notification</param>
        /// <param name="message">Notification message</param>
        /// <param name="controller">Controller to send to</param>
        /// <param name="action">Controller action</param>
        /// <param name="actionId">Action id</param>
        void SendNotification(
            User user,
            Notification.Categories category,
            string message,
            string controller = null,
            string action = null,
            int? actionId = null);

        /// <summary>
        /// Marks all notifications for the passed <see cref="User"/> as read.
        /// </summary>
        /// <param name="user">User to mark notifications as read for.</param>
        void MarkAllAsReadForUser(User user);

        /// <summary>
        /// Deletes a <see cref="Notification"/>.
        /// </summary>
        /// <param name="notification">Entity to delete.</param>
        void Delete(Notification notification);

        /// <summary>
        /// Get the object responsible for dealing with sending emails to users within the system
        /// </summary>
        /// <returns>Returns a <see cref="IMailHandler"/> for sending emails directly to a user</returns>
        IMailHandler GetEmailHandler();

        /// <summary>
        /// Marks the <see cref="Notification"/> passed in as read.
        /// </summary>
        /// <param name="unreadNotification">The <see cref="Notification"/> to mark as read.</param>
        void MarkAsRead(Notification unreadNotification);
    }
}
