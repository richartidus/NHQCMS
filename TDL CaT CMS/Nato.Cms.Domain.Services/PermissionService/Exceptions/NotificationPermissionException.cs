using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when a <see cref="User"/> does not have permission to work with a <see cref="Notification"/>.
    /// </summary>
    public class NotificationPermissionException : BasePermissionException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationPermissionException"/> class.
        /// </summary>
        /// <param name="notification"><see cref="Notification"/> access attempt was made against.</param>
        /// <param name="user"><see cref="User"/> attempting to perform the operation.</param>
        public NotificationPermissionException(Notification notification, User user)
            : base($"{nameof(Notification)} {notification.Id} is not for {nameof(User)} {user.Id}.")
        {
            Notification = notification;
            User = user;
        }

        /// <summary>
        /// Gets the <see cref="Notification"/> that caused the exception.
        /// </summary>
        public Notification Notification { get; }

        /// <summary>
        /// Gets the <see cref="User"/> that cause the exception.
        /// </summary>
        public User User { get; }
    }
}
