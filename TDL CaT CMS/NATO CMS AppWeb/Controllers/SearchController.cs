using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for document search views
    /// </summary>
    public class SearchController : Controller
    {

        /// <summary>
        /// Returns view for searching a groups change proposals
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult ChangeProposals(int groupId)
        {
            return View();
        }

        /// <summary>
        /// Returns a view for searching a groups papers
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [GroupSideBar("groupId")]
        public ActionResult Papers(int groupId)
        {
            return View();
        }
    }
}