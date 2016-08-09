using System.Collections.Generic;
using Nato.Cms.Domain.Models;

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
        /// Gets or sets the ID of the current user.
        /// </summary>
        public int CurrentUserId { get; set; }
    }
}