using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Administrator actions
    /// </summary>
    public class AdministratorController : Controller
    {
        //
        // GET: /Administrator/
        [RequireSuperUser]
        public ActionResult Index()
        {
            return View("Index");
        }

        public new RedirectToRouteResult RedirectToAction(string action, string controller)
        {
            return base.RedirectToAction(action, controller);
        }
	}
}