using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Notifications
    /// </summary>
    public class NotificationController : CmsController
    {
        public NotificationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Gets the home page of the controller.
        /// </summary>
        /// <returns>View containing a list of notifications.</returns>
        public ActionResult Index()
        {
            var userEmail = GetCurrentUser().CmsUser.Email;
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
            var currentUser =
                GetRepository<User>()
                    .Get()
                    .FirstOrDefault(x => x.Email.ToLower() == Membership.GetUser().Email.ToLower());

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
            var currentUser =
                GetRepository<User>()
                    .Get()
                    .FirstOrDefault(x => x.Email.ToLower() == Membership.GetUser().Email.ToLower());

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
    }
}
