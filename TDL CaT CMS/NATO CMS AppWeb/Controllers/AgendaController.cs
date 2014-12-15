using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;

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
               Meeting_Number = meetingForGroup.Number,
            };

            return View(viewModel);
        }

        /// <summary>
        /// We must order by the Section_Order. We populate the "add section header" dropdown list using this method.
        /// </summary>
        /// <returns>SectionHeaderItems in Json format.</returns>
        [HttpGet]
        public JsonResult GetListOfSectionHeadersAsJson()
        {

            // This shoud be replaced with the database call.
            var sectionHeaders = new List<SectionHeaderItems>
            {
                new SectionHeaderItems { Id = 1, Repeating = false, Section_Title = "Meeting Introduction", Section_Order = 5 },
                new SectionHeaderItems { Id = 2, Repeating = true, Section_Title = "Reports", Section_Order = 20 },
                new SectionHeaderItems { Id = 8, Repeating = true, Section_Title = "DECISIONS AND TASKING BY THE C3 BOARD AND CAP 1", Section_Order = 3 },
                new SectionHeaderItems { Id = 4, Repeating = false, Section_Title = "MAINTENANCE AND DEVELOPMENT OF BIT-ORIENTED NPIS FOR TDLs", Section_Order = 2 },
                new SectionHeaderItems { Id = 5, Repeating = false, Section_Title = "NATO BALLISTIC MISSILE DEFENCE(BMD) (NATO ONLY SESSION)  ", Section_Order = 1 },                
            };

            var orderedSectionHeaders = sectionHeaders
                .OrderByDescending(x => x.Section_Order)
                .ToList();

            return Json(orderedSectionHeaders, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// When the data is posted back into here, we check it (is it valid data) and if so - we save it!
        /// </summary>
        /// <param name="updatedSectionheader"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateListOfSectionHeaders(SectionHeaderItems updatedSectionheader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// When we want to create a new section header, we check if it is valid and then save it!
        /// </summary>
        /// <param name="newSectionHeader"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AddNewSectionHeader(SectionHeaderItems newSectionHeader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Based on the Section Header Id, we return the pertaining Agenda Items.
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetAgendaItems(int Id)
        {
            var something = new List<SectionHeaderItems>{
                new SectionHeaderItems { Id = Id, Repeating = true, Section_Title = "Meeting Introduction MAINTENANCE AND DEVELOPMENT OF BIT-ORIENTED NPIS FOR TDLs", Section_Order = 5 },
            };
            return Json(something, JsonRequestBehavior.AllowGet);
        }

	}
}