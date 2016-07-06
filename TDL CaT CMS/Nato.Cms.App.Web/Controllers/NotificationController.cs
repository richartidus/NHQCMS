using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Notifications;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UrlService;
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
        private readonly NotificationService _notificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="mailHandler">Handler to send mail messages with.</param>
        /// <param name="urlService">Service for resolving URLs to the application.</param>
        public NotificationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService)
            : base(logger, unitOfWork)
        {
            _notificationService = new NotificationService(unitOfWork, mailHandler, urlService);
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
            ActionResult action;
            var currentUser = GetCurrentUser();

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

            return action;
        }

        /// <summary>
        /// Deletes a <see cref="Notification"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the <see cref="Notification"/> to delete.</param>
        /// <returns>Confirmation view to delete <see cref="Notification"/>.</returns>
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var notificationToDelete = UnitOfWork.GetRepository<Notification>().Get(id);
            RequireNotificationIsForCurrentUser(notificationToDelete);

            return View(new DeleteNotificationViewModel(notificationToDelete));
        }

        /// <summary>
        /// Processes a request to delete a <see cref="Notification"/>.
        /// </summary>
        /// <param name="model">Details of the notification to delete.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public RedirectToRouteResult Delete(DeleteNotificationViewModel model)
        {
            var notificationToDelete = UnitOfWork.GetRepository<Notification>().Get(model.Id);
            RequireNotificationIsForCurrentUser(notificationToDelete);

            _notificationService.Delete(notificationToDelete);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Deletes all notifications for the currently logged in user.
        /// </summary>
        /// <returns>Redirect to the index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public RedirectToRouteResult DeleteAll()
        {
            _notificationService.DeleteAllForUser(GetCurrentUser());
            return RedirectToAction("Index");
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
        /// <exception cref="BasePermissionException">Thrown if notification is not for the current user.</exception>
        private void RequireNotificationIsForCurrentUser(Notification notification)
        {
            if (notification.User.Id != GetCurrentUser().Id)
            {
                throw new BasePermissionException(
                    $"{nameof(Notification)} {notification.Id} is not for {nameof(User)} {GetCurrentUser().Id}.");
            }
        }
    }
}
