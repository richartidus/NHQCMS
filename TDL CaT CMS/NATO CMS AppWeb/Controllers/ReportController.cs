using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.ViewModels;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;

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
        public JsonResult GetReportSectionHeaders(ReportViewModel reportViewModel)
        {
            var report = repository.ReportRepository
                .Get((reports) => reports.Id == reportViewModel.Id)
                .FirstOrDefault();

            report.ReportSectionHeader = repository.ReportSectionHeaderRepository
                .Get(sh => sh.ReportId == report.Id)
                .ToList();

            var sectionHeaders = report.GetReportSectionHeaders();

            var sectionHeaderViewModel = new List<ReportSectionHeaderViewModel>();

            foreach (var sectionheader in sectionHeaders)
            {
                sectionHeaderViewModel.Add(
                    new ReportSectionHeaderViewModel
                    {
                        Id = sectionheader.Id,
                        Name = sectionheader.Name,
                        Position = sectionheader.Position,
                    }
                );
            }

            return Json(sectionHeaderViewModel, JsonRequestBehavior.AllowGet);
        }
	}
}