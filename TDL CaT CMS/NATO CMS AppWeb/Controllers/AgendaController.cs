using Nato.Cms.App.Web.Filters;
using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class AgendaController : Controller
    {
        //
        // GET: /Agenda/
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Given a Meeting Id, we return the matching Agenda for the Meeting.
        /// </summary>
        /// <returns>View with Manage Agenda options.</returns>
        [RequireUserInGroupWithRoleFromMeetingAttribute("id", Cms.Models.Domain.Account.Roles.Manager)]
        public ActionResult Manage(int id)
        {
            ViewBag.id = id;
            return View();

        }
	}
}