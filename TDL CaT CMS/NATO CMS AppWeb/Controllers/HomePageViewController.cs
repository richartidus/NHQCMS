using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomePageViewController : Controller
    {
        // GET: HomePageView
        public ActionResult Save(HomeGroupModel model)
        {
            return View();
        }
    }
}