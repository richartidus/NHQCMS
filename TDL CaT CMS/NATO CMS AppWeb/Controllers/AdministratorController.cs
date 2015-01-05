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
    [RequireSuperUser]
    public class AdministratorController : Controller
    {
        /// <summary>
        /// Gets a view showing a list of links to administrative options.
        /// </summary>
        /// <returns>View containing list of links to admin pages.</returns>
        public ActionResult Index()
        {
            return View("Index");
        }
	}
}