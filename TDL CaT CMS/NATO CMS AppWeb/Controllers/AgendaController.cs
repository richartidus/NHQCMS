using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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
        public ActionResult Manage(int? meetingId)
        {
            throw new NotImplementedException();
        }
	}
}