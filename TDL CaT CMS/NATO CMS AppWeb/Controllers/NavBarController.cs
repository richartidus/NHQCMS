using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the nav bar
    /// </summary>
    public class NavBarController : Controller
    {
        /// <summary>
        /// Returns the navbar
        /// </summary>
        /// <returns>Navbar as partial view</returns>
        public PartialViewResult NavBar()
        {
            return PartialView("_NavBar");
        }
	}
}