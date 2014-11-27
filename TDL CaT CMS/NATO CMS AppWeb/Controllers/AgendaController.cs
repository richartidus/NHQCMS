using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class AgendaController : Controller
    {
        /// <summary>
        /// Repository this controller will use.
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public AgendaController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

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
            var meetingForGroup = _repositoryFacade.MeetingRepository.Get(id);
            var viewModel = new AgendaViewModel
            {
               Meeting_Number = meetingForGroup.Number
            };

            return View(viewModel);
        }
	}
}