using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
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
        /// Deletes a notification.
        /// </summary>
        /// <param name="id">The notification to delete.</param>
        /// <returns>Redirect to the notifications page on success.</returns>
        public ActionResult Delete(int id)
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
                GetRepository<Notification>().Delete(notification.Id);

                action = RedirectToAction("Index", "Notification");
            }

            return action;
        }

        /// <summary>
        /// Deletes all notifications for the currently logged in user.
        /// </summary>
        /// <returns>Redirect to the index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAll()
        {
            _notificationService.DeleteAllNotifications(GetCurrentUser());
            return RedirectToAction("Index");
        }
    }
}
