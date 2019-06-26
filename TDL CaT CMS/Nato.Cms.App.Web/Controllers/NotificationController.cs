using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Notifications.
    /// </summary>
    public class NotificationController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="notificationService">Service for notifications within the application.</param>
        public NotificationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            INotificationService notificationService)
            : base(logger, unitOfWork)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// Gets the home page of the controller.
        /// </summary>
        /// <returns>View containing a list of notifications.</returns>
        public ActionResult Index()
        {
            var userEmail = GetCurrentUser().Email;
            var notifications =
                GetRepository<Notification>()
                    .Get()
                    .Where(x => x.User.Email.ToLower() == userEmail.ToLower())
                    .OrderByDescending(x => x.Time);

            return View("Index", notifications);
        }

        /// <summary>
        /// Marks a notification as read, then redirects.
        /// </summary>
        /// <param name="id">ID of the notification to open.</param>
        /// <returns>Redirect to notification controller/action or notification page if none exists.</returns>
        public ActionResult Open(int id)
        {
            ActionResult action = null;
            var currentUser = GetCurrentUser();
            try
            {
                var notification = GetRepository<Notification>().Get(id);

                if (notification == null || notification.User.Email.ToLower() != currentUser.Email.ToLower())
                {
                    action = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                }
                else
                {
                    notification.Read = true;
                    GetRepository<Notification>().Save(notification);

                    if (!string.IsNullOrWhiteSpace(notification.Action)
                        && !string.IsNullOrWhiteSpace(notification.Controller))
                    {
                        if (notification.ActionId == null)
                        {
                            action = RedirectToAction(notification.Action, notification.Controller);
                        }
                        else
                        {
                            action = RedirectToAction(
                                notification.Action,
                                notification.Controller,
                                new { id = notification.ActionId });
                        }
                    }
                    else
                    {
                        action = RedirectToAction("Index", "Notification");
                    }
                }
            }
            catch (EntityNotFoundException)
            {
                var error = new ErrorAlertView
                {
                    Title = "Notification Deleted",
                    Message = "This Link is unavailable, as the system notification for this item has been deleted." +
                            " Please browse to the item indicated in the e-mail directly via the NHQC3S CMS document search tools."
                };
                action = error.ErrorViewResult;
            }

            return action;
        }

        /// <summary>
        /// Processes a request to retrieve the delete <see cref="Notification"/>s modal.
        /// </summary>
        /// <param name="ids">The ids of <see cref="Notification"/> objects to retrieve.</param>
        /// <returns>The modal for deleting <see cref="Notification"/>objects.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteNotificationsModal(IEnumerable<int> ids)
        {
            var viewModels = ids ?? new List<int>();
            return PartialView("_DeleteNotificationsConfirmationModal", viewModels);
        }

        /// <summary>
        /// Processes a request to retrieve the Mark Selected <see cref="Notification"/>s as Read modal.
        /// </summary>
        /// <param name="ids">The ids of <see cref="Notification"/> objects to retrieve.</param>
        /// <returns>The modal for marking <see cref="Notification"/> as read.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult MarkSelectedNotificationsAsReadModal(IEnumerable<int> ids)
        {
            var viewModels = ids ?? new List<int>();
            return PartialView("_MarkSelectedNotificationsAsReadConfirmationModal", viewModels);
        }

        /// <summary>
        /// Delete a selection of <see cref="Notification"/>.
        /// </summary>
        /// <param name="ids">The Ids of the <see cref="Notification"/> to be deleted.</param>
        /// <returns>The result of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteNotifications(IEnumerable<int> ids)
        {
            // Get all of the notifications requested.
            var notifications = _notificationService.GetAll()
                .Where(notification => ids.Contains(notification.Id))
                .ToList();

            foreach (var notification in notifications)
            {
                // Validate each notification, if they are valid, delete.
                RequireNotificationIsForCurrentUser(notification);
                _notificationService.Delete(notification);
            }

            // Create a temporary feedback message for when the page is reloaded.
            if (notifications.Any())
            {
                TempData["Message"] = new ProcessViewModelMessage(MessageType.Success, "Notification deleted successfully.");
            }

            return default(ActionResult);
        }

        /// <summary>
        /// Marks the selected <see cref="Notification"/>s as read.
        /// </summary>
        /// <param name="ids">The Ids of the <see cref="Notification"/> to be marked as read.</param>
        /// <returns>The result of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult MarkSelectedAsRead(IEnumerable<int> ids)
        {
            // Get all of the notifications requested.
            var notifications = _notificationService.GetAll()
                .Where(notification => ids.Contains(notification.Id))
                .ToList();

            if (notifications.All(notification => notification.Read))
            {
                TempData["Message"] = new ProcessViewModelMessage(MessageType.Error, $"{notifications.Count} Notification(s) already marked as read.");
            }
            else
            {
                foreach (var notification in notifications)
                {
                    // Validate each notification, if they are valid, mark as read.
                    RequireNotificationIsForCurrentUser(notification);
                    _notificationService.MarkAsRead(notification);
                }

                // Create a temporary feedback message for when the page is reloaded.
                if (notifications.Any())
                {
                    TempData["Message"] = new ProcessViewModelMessage(MessageType.Success, $"{notifications.Count} Notification(s) successfully marked as read.");
                }
            }

            return default(ActionResult);
        }

        /// <summary>
        /// Marks all notifications as read for the currently logged in user.
        /// </summary>
        /// <returns>Redirect to the index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public RedirectToRouteResult MarkAllAsRead()
        {
            _notificationService.MarkAllAsReadForUser(GetCurrentUser());
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Requires the currently logged in <see cref="User"/> to be assigned to the provided <see cref="Notification"/>.
        /// </summary>
        /// <param name="notification">Notification current user must be assigned to.</param>
        /// <exception cref="NotificationPermissionException">Thrown if notification is not for the current user.</exception>
        private void RequireNotificationIsForCurrentUser(Notification notification)
        {
            var currentUser = GetCurrentUser();

            if (notification.User.Id != currentUser.Id)
            {
                throw new NotificationPermissionException(notification, currentUser);
            }
        }
    }
}
