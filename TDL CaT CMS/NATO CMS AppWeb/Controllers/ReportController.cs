using Nato.Cms.Data;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing requests to view and manipulate a Meeting Report.
    /// </summary>
    public class ReportController : Controller
    {
        /// <summary>
        /// Pipeline to the database. This can be overridden on construction for test
        /// </summary>
        private readonly RepositoryFacade repository = default(RepositoryFacade);

        /// <summary>
        /// Constructor used for changing the repository to that of a mocked repository.
        /// </summary>
        /// <param name="repository">Mocked item from one of the Repository Interfaces.</param>
        public ReportController(RepositoryFacade repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Navigate to /Report to get the default Index result.
        /// </summary>
        /// <returns> Returns the Report's Index.cshtml view.</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Returns all the section headers for a given meeting.
        /// </summary>
        /// <param name="meetingId">The Unique Identifier of the meeting to return data for.</param>
        /// <returns>A JSON object representation of the related section headers.</returns>
        [HttpPost]
        public JsonResult GetReportSectionHeaders(int meetingId)
        {
            var listOfSectionHeaders = repository.ReportRepository.Get(rr => rr.MeetingId == meetingId);
            return Json(listOfSectionHeaders, JsonRequestBehavior.AllowGet);
        }
	}
}