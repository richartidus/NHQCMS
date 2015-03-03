using Nato.Cms.App.Web.Filters;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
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
        public ActionResult Index(int id)
        {
            var report = repository.ReportRepository.Get(id);
            var groupId = report.Meeting.GroupId;
            var viewModel = new ReportViewModel
            {
                Id = id,
                GroupId = groupId
            };
            return View(viewModel);
        }

        /// <summary>
        /// Returns all the section headers for a given meeting.
        /// </summary>
        /// <param name="meetingId">The Unique Identifier of the meeting to return data for.</param>
        /// <returns>A JSON object representation of the related section headers.</returns>
        [HttpPost]
        //[RequireUserInGroupWithRoleFromMeetingAttribute("id", Cms.Models.Domain.Account.Roles.Manager)]
        public JsonResult GetReportSectionHeaders(ReportViewModel reportViewModel)
        {
            var report = GetReportWithSectionHeaders(reportViewModel.Id);
            var sectionHeadersAsViewModel = ConvertReportSectionHeadersToViewModel(report);
            return Json(sectionHeadersAsViewModel, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Takes a new Section Header from the View and stores this inside of the Database.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel">Data from the view containing the new Section Header</param>
        /// <returns>JSON success/fail.</returns>
        [HttpPost]
        public JsonResult SaveReportSectionHeader(ReportSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            return SaveSectionHeader(reportSectionHeaderViewModel);
        }

        /// <summary>
        /// Processes the data from the view.
        /// </summary>
        /// <param name="reportAgendaItemViewModel">Data from the view, this is converted to a Domain Model.</param>
        /// <returns>Returns a JSON result containing the successfulness of the transaction</returns>
        [HttpPost]
        public JsonResult SaveReportAgendaItem(ReportAgendaItemViewModel reportAgendaItemViewModel)
        {
            return SaveAgendaItem(reportAgendaItemViewModel);
        }

        /// <summary>
        /// Method responsible for actually saving the section header. Performs validation on the view model
        /// to ensure that the data is valid.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel">The data from the view model.</param>
        /// <returns>JSON result returns whether the process was successful or not.</returns>
        private JsonResult SaveSectionHeader(ReportSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var sectionHeader = ConvertSectionHeaderToDomainModel(reportSectionHeaderViewModel);
                repository.ReportSectionHeaderRepository.Save(sectionHeader);
                returnable.Success = true;
            }
            catch (DbUpdateException)
            {
                returnable.ExceptionMessage = "There was an error whilst trying to save the item.";
            }
            catch (ArgumentNullException)
            {
                returnable.ExceptionMessage = "Name cannot be null";
            }
            catch (ArgumentOutOfRangeException)
            {
                returnable.ExceptionMessage = "Name cannot be greater than 256 characters";
            }
            catch (ArgumentException)
            {
                returnable.ExceptionMessage = "Name cannot be white space";
            }
            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        private JsonResult SaveAgendaItem(ReportAgendaItemViewModel reportAgendaItemViewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var agendaItem = ConvertAgendaItemToDomainModel(reportAgendaItemViewModel);
                repository.ReportAgendaItemRepository.Save(agendaItem);
                returnable.Success = true;
            }
            catch (DbUpdateException)
            {
                returnable.ExceptionMessage = "There was an error whilst trying to save the item.";
            }
            catch (ArgumentNullException)
            {
                returnable.ExceptionMessage = "Name cannot be null";
            }
            catch (ArgumentOutOfRangeException)
            {
                returnable.ExceptionMessage = "Name cannot be greater than 256 characters";
            }
            catch (ArgumentException)
            {
                returnable.ExceptionMessage = "Name cannot be white space";
            }
            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Based on a Report Id, return that given Report from the Database with the associated
        /// Report Section Headers. The Report Section Headers can be accessed using the 
        /// <see cref="GetReportSectionHeaders()"/> on the Report.
        /// </summary>
        /// <param name="reportId">The known Id of the report you want to return from the Database.</param>
        /// <returns>A single report with the Report Section Headers populated.</returns>
        private Report GetReportWithSectionHeaders(int reportId)
        {
            var report = repository.ReportRepository
                .Get((reports) => reports.Id == reportId)
                .FirstOrDefault();

            if (report != null)
            {
                report.ReportSectionHeaders = repository.ReportSectionHeaderRepository
                    .Get(sh => sh.ReportId == report.Id)
                    .ToList();
            }
            return report;
        }

        /// <summary>
        /// Given a Report with a populated ReportSectionHeader list, return the ReportSectionHeader list
        /// as a view model containing just the Id, Name and Position of each Report Section Header.
        /// </summary>
        /// <param name="report">A Report with the Section Header property populated.</param>
        /// <returns>The Report Section Headers in View Model format (containing Id, Name and Position).</returns>
        private IEnumerable<ReportSectionHeaderViewModel> ConvertReportSectionHeadersToViewModel(Report report)
        {
            var reportSectionHeaderViewModel = new List<ReportSectionHeaderViewModel>();
            if (report != null)
            {
                var sectionHeaders = report.ReportSectionHeaders;
                foreach (var sectionheader in sectionHeaders)
                {
                    reportSectionHeaderViewModel.Add(
                        new ReportSectionHeaderViewModel
                        {
                            Id = sectionheader.Id,
                            Name = sectionheader.Name,
                            Position = sectionheader.Position,
                        }
                    );
                }
                reportSectionHeaderViewModel = OrderSectionHeaders(reportSectionHeaderViewModel);
            }
            return reportSectionHeaderViewModel;
        }

        /// <summary>
        /// Order the Section Headers based on the position.
        /// </summary>
        /// <param name="unorderedSectionHeaders"></param>
        /// <returns></returns>
        private List<ReportSectionHeaderViewModel> OrderSectionHeaders(IEnumerable<ReportSectionHeaderViewModel> unorderedSectionHeaders)
        {
            var orderedSectionHeaders = unorderedSectionHeaders
                .OrderBy(sh => sh.Position);
            return orderedSectionHeaders.ToList();
        }

        /// <summary>
        /// Takes Section Header data from the view (view-model) and produces the actual model.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel"></param>
        /// <returns></returns>
        private ReportSectionHeader ConvertSectionHeaderToDomainModel(ReportSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            var sectionHeader = new ReportSectionHeader(reportSectionHeaderViewModel.Id)
            {
                Name = reportSectionHeaderViewModel.Name,
                Position = reportSectionHeaderViewModel.Position,
                ReportId = reportSectionHeaderViewModel.ReportId
            };
            return sectionHeader;
        }

        /// <summary>
        /// Changes a Report Agenda Item view model to a domain model.
        /// </summary>
        /// <param name="reportAgendaItemViewModel">The data from the view.</param>
        /// <returns>Domain Model.</returns>
        private ReportAgendaItem ConvertAgendaItemToDomainModel(ReportAgendaItemViewModel reportAgendaItemViewModel)
        {
            var agendaItem = new ReportAgendaItem(reportAgendaItemViewModel.Id)
            {
                Name = reportAgendaItemViewModel.Name,
                Position = reportAgendaItemViewModel.Position,
                ReportSectionHeaderId = reportAgendaItemViewModel.SectionHeaderId
            };
            return agendaItem;
        }

        /// <summary>
        /// Order the Agenda Items based on the position.
        /// </summary>
        /// <param name="unorderedSectionHeaders"></param>
        /// <returns></returns>
        private List<ReportAgendaItemViewModel> OrderAgendaItems(IEnumerable<ReportAgendaItemViewModel> unorderedAgendaItems)
        {
            var orderedAgendaItems = unorderedAgendaItems
                .OrderBy(sh => sh.Position);
            return orderedAgendaItems.ToList();
        }

        /// <summary>
        /// Given a Section Header, return all the Agenda Items pertaining to that Section Header.
        /// </summary>
        /// <param name="viewModel">Id of the Section Header from the view.</param>
        /// <returns>List of View Model Agenda Items.</returns>
        [HttpPost]
        public JsonResult GetAgendaItems(ReportSectionHeaderViewModel viewModel)
        {
            var agendaItems = default(IEnumerable<ReportAgendaItemViewModel>);

            var sectionHeader = repository.ReportSectionHeaderRepository
                .Get((reportSectionHeader) => reportSectionHeader.Id == viewModel.Id)
                .FirstOrDefault();

            if (sectionHeader != null)
            {
                var agendaItem = repository.ReportAgendaItemRepository
                .Get((reportAgendaItem) => reportAgendaItem.ReportSectionHeaderId == sectionHeader.Id);
                agendaItems = convertListOfAgendaItemsToViewModel(agendaItem);
            }

            return Json(agendaItems, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Given a list of Report Agenda Items from the database, convert these to the view model.
        /// </summary>
        /// <param name="listOfAgendaItems"></param>
        /// <returns></returns>
        private IEnumerable<ReportAgendaItemViewModel> convertListOfAgendaItemsToViewModel(IEnumerable<ReportAgendaItem> listOfAgendaItems)
        {
            var reportAgendaItemViewModel = new List<ReportAgendaItemViewModel>();
            foreach (var agendaItem in listOfAgendaItems)
            {
                var viewModel = new ReportAgendaItemViewModel
                {
                    Id = agendaItem.Id,
                    Name = agendaItem.Name,
                    Position = agendaItem.Position,
                    SectionHeaderId = agendaItem.ReportSectionHeaderId
                };
                reportAgendaItemViewModel.Add(viewModel);
            }
            return OrderAgendaItems(reportAgendaItemViewModel);
        }

        [HttpPost]
        public JsonResult GetExistingReferences(ReportReferencesViewModel viewModel)
        {
            var viewModelRefernces = new List<ReportReferencesViewModel>();
            var references = repository.ReportReferencesRepository
                .Get(r => r.ReportAgendaItemId == viewModel.DocumentId
                && r.DocumentTypeId == viewModel.DocumentTypeId
                && r.ReportAgendaItemId == viewModel.AgendaId);
            if (references.Count() > uint.MinValue)
            {
                viewModelRefernces = ConvertReferencesToViewModel(references);
            }

            return Json(viewModelRefernces, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Converts a Reference Domain model into a Reference view model.
        /// </summary>
        /// <param name="references"></param>
        /// <returns></returns>
        private List<ReportReferencesViewModel> ConvertReferencesToViewModel(IEnumerable<ReportReference> references)
        {
            var returnable = default(List<ReportReferencesViewModel>);
            foreach (var reference in references)
            {
                returnable.Add(
                    new ReportReferencesViewModel
                    {
                        RevisionId = reference.DocumentId,
                        Order = reference.Order,
                        Group = reference.Document.Meeting.Group.Name,
                        Type = reference.DocumentType.Name,
                        RevisionName = reference.Document.Name,
                        Id = reference.Id
                    });
            }
            returnable = returnable.OrderBy(r => r.Order)
                .ToList();
            return returnable;
        }


    }
}
