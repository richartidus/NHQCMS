using Nato.Cms.App.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Nation views
    /// </summary>
    public class NationController : Controller
    {
        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult New()
        {
            return View("New", new NationViewModel());
        }

        public ActionResult Create([Bind(Exclude="Id")]NationViewModel model)
        {
            if(ModelState.IsValid)
            {

            }

            return View("New",model);
        }
	}
}