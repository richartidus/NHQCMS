using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Collections.Generic;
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

        /// <summary>
        /// Returns a list of Agenda Section Header items for displaying on the view.
        /// </summary>
        /// <returns> ### Currently just returns some test items ### </returns>
        public JsonResult PopulateSectionHeaders()
        {
            return Json(
                    new List<SectionHeaderItems> 
                    { 
                        new SectionHeaderItems { Id = 1, Repeating = false, Section_Order = 5, Section_Title = "Section Header Test 1" },
                        new SectionHeaderItems { Id = 2, Repeating = false, Section_Order = 10, Section_Title = "Section Header Test 2" },
                        new SectionHeaderItems { Id = 3, Repeating = true, Section_Order = 15, Section_Title = "Section Header Test 3" },
                    }, JsonRequestBehavior.AllowGet
            );
        }
	}
}