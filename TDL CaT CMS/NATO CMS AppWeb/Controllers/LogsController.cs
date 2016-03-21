using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for viewing Logs.
    /// </summary>
    public class LogsController : Controller
    {
        /// <summary>
        /// View for viewing logs.
        /// </summary>
        /// <returns>Index page.</returns>
        public ActionResult Index()
        {
            return View();
        }
    }
}