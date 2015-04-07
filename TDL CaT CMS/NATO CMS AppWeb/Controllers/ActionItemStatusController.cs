using Nato.Cms.App.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemStatusController : Controller
    {
        /// <summary>
        /// Given a particular meeting and HoD, return the outstanding Action Items.
        /// </summary>
        /// <param name="viewModel">The Meeting Id and HoD Id.</param>
        /// <returns>An ActionItemResponse view model.</returns>
        public ActionResult Index(ActionItemStatusViewModel viewModel)
        {
            var actionItemResponseViewModel = new List<MeetingActionItemStatusListViewModel>();
            return View();
        }


	}
}