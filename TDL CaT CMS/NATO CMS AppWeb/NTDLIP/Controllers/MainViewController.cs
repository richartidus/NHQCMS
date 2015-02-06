using System.Web.Mvc;
using Nato.Cms.Data.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    public class MainViewController : Controller
    {
        private readonly NTDLIPFacade _facade;

        public MainViewController(NTDLIPFacade facade)
        {
            _facade = facade;
        }

        public ActionResult Index()
        {
            return View("../../NTDLIP/Views/MainView/Index");
        }
    }
}