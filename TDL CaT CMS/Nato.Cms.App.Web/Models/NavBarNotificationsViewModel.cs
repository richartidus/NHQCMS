using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using System.Linq;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents the notifications within the navigation bar.
    /// </summary>
    public class NavBarNotificationsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavBarNotificationsViewModel"/> class.
        /// </summary>
        /// <param name="notifications">The unread notifications for a user.</param>
        /// <param name="currentUserId">The ID of the current user.</param>
        public NavBarNotificationsViewModel(IEnumerable<Notification> notifications, int currentUserId)
        {
            UnreadNotifications = notifications;
            CurrentUserId = currentUserId;
        }

        /// <summary>
        /// Gets or sets the unread notifications within the system for a user.
        /// </summary>
        public IEnumerable<Notification> UnreadNotifications { get; set; }

        /// <summary>
        /// Gets a value indicating whether the model has any unread <see cref="Notification.Categories.Action"/> notifications.
        /// </summary>
        public bool HasActionNotifications => UnreadNotifications.Any(notification => notification.Category == Notification.Categories.Action);

        /// <summary>
        /// Gets a value indicating whether the model has any unread <see cref="Notification.Categories.Information"/> notifications.
        /// </summary>
        public bool HasInformationNotifications => UnreadNotifications.Any(notification => notification.Category == Notification.Categories.Information);

        /// <summary>
        /// Gets or sets the ID of the current user.
        /// </summary>
        public int CurrentUserId { get; set; }
    }
}