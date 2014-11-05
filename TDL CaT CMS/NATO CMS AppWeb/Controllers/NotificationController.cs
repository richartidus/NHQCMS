using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.Data;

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
        /// <param name="repositoryFacade"></param>
        public NotificationController(RepositoryFacade repositoryFacade)
        {
            m_repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Gets the home page of the controller.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var userEmail = Membership.GetUser().Email;

            var notifications = m_repositoryFacade.NotificationRepository.Get().Where(x => x.User.Email == userEmail);
            return View("Index", notifications);
        }
    }
}