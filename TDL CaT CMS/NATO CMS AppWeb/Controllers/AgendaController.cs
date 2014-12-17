using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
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
            var sectionHeaders = _repositoryFacade.SectionHeaderRepository.Get();
            var orderedSectionHeaders = default(IEnumerable<SectionHeader>);

            if (sectionHeaders != null)
            {
                orderedSectionHeaders = sectionHeaders
                    .OrderByDescending(x => x.Position)
                    .ToList();
            }

            return Json(orderedSectionHeaders, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// When the data is posted back into here, we check it (is it valid data) and if so - we save it!
        /// </summary>
        /// <param name="updatedSectionheader"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateListOfSectionHeaders(SectionHeader updatedSectionheader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// When we want to save a new Section Header in the database, we pass the Section Header object into this method call.
        /// </summary>
        /// <param name="newSectionHeader">The new Section Header we want to save in the database.</param>
        /// <returns>
        /// In a Json representation:
        /// Success = true if the new Section Header was saved without incident in the database (else false).
        /// Exception = null if Success = true. Else, the exception message and validation error(s) otherwise.
        /// </returns>
        [HttpPost]
        public JsonResult AddNewSectionHeader(SectionHeader newSectionHeader)
        {
            var success   = default(Boolean);
            var exception = default(String);

            try
            {
                _repositoryFacade.SectionHeaderRepository.Save(newSectionHeader);
                success = true; // We were able to save, thus we were successful.
            }
            catch (DbEntityValidationException ex)
            {
                // Retrieve the error messages as a list of strings.
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(exp => exp.ValidationErrors)
                    .Select(ve => ve.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = String.Join("; ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = String.Concat(ex.Message, "The validation errors are: ", fullErrorMessage);

                success   = false;            // Set the flag for a failing save.
                exception = exceptionMessage; // Add the error message to the json result.
            }

            return Json(new { Success = success, Exception = exception }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Based on the Section Header Id, we return the pertaining Agenda Items.
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetAgendaItems(int Id)
        {
            throw new NotImplementedException();
        }

	}
}