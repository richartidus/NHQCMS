using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class DocumentGenerationController : Controller
    {
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}