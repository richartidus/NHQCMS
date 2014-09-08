using Nato.Cms.App.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class GroupController : Controller
    {
        
        
        
        
        
        
        /// <summary>
        /// Returns the index view for the groups
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var groups = new List<GroupViewModel>();
            return View("Index",groups);
        }
	}
}