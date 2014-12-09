using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.Data;
using Nato.Cms.App.Web.Users;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Notifications
    /// </summary>
    public class NotificationController : Controller
    {
        /// <summary>
        /// Repositories to use for DB access
        /// </summary>
        private readonly RepositoryFacade m_repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Creates a new NotificationController and sets the repository facade to use.
        /// </summary>
        /// <param name="repositoryFacade">The repository facade to use for data access.</param>
        public NotificationController(RepositoryFacade repositoryFacade)
        {
            m_repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Gets the home page of the controller.
        /// </summary>
        /// <returns>View containing a list of notifications.</returns>
        public ActionResult Index()
        {
            var userEmail = Membership.GetUser().Email;
            var notifications = m_repositoryFacade.NotificationRepository.Get().Where(x => x.User.Email == userEmail).OrderByDescending(x => x.Time);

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
            var currentUser = m_repositoryFacade.UserRepository.Get().FirstOrDefault(x => x.Email == Membership.GetUser().Email);

            var notification = m_repositoryFacade.NotificationRepository.Get(id);

            if (notification == null || notification.User.Email != currentUser.Email)
            {
                action = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            else
            {
                notification.Read = true;
                m_repositoryFacade.NotificationRepository.Save(notification);

                if (!string.IsNullOrWhiteSpace(notification.Action)
                    && !string.IsNullOrWhiteSpace(notification.Controller))
                {
                    action = RedirectToAction(notification.Action, notification.Controller);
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
            var currentUser = m_repositoryFacade.UserRepository.Get().FirstOrDefault(x => x.Email == Membership.GetUser().Email);

            var notification = m_repositoryFacade.NotificationRepository.Get(id);

            if (notification == null || notification.User.Email != currentUser.Email)
            {
                action = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            else
            {

                m_repositoryFacade.NotificationRepository.Delete(notification.Id);

                action = RedirectToAction("Index", "Notification");
            }

            return action;
        }
    }
}