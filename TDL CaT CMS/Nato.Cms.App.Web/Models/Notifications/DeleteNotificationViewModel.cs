using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Notifications
{
    /// <summary>
    /// View model for archiving a <see cref="Notification"/>.
    /// </summary>
    public class DeleteNotificationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteNotificationViewModel"/> class.
        /// </summary>
        /// <param name="notification">Domain model being deleted.</param>
        public DeleteNotificationViewModel(Notification notification)
        {
            Id = notification.Id;
            Time = notification.Time;
            Message = notification.Message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteNotificationViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public DeleteNotificationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets database ID of the <see cref="Notification"/> to delete.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the time the <see cref="Notification"/> was created at.
        /// </summary>
        public DateTime Time { get; private set; }

        /// <summary>
        /// Gets the message content of the <see cref="Notification"/>.
        /// </summary>
        public string Message { get; private set; }
    }
}