using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.PanelPartial;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling <see cref="Agenda"/> management.
    /// </summary>
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    public class AgendaController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaSectionHeader"/> entities.
        /// </summary>
        private readonly AgendaSectionHeaderService _agendaSectionHeaderService;

        /// <summary>
        /// Service to use when working with <see cref="AgendaAgendaItem"/> entities.
        /// </summary>
        private readonly AgendaAgendaItemService _agendaAgendaItemService;

        /// <summary>
        /// Service to use when working with <see cref="AgendaReference"/> entities.
        /// </summary>
        private readonly AgendaReferenceService _agendaReferenceService;

        /// <summary>
        /// Service to use when working with <see cref="AgendaAction"/> entities.
        /// </summary>
        private readonly AgendaActionService _agendaActionService;

        /// <summary>
        /// Service to use when working with <see cref="AgendaActionItem"/> entities.
        /// </summary>
        private readonly AgendaActionItemService _agendaActionItemService;

        /// <summary>
        /// Builder for exisiting <see cref="AgendaActionItem"/>s.
        /// </summary>
        private readonly UpdateAgendaActionItemDomainModelBuilder _updateAgendaActionItemDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public AgendaController(ILogger logger, UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _agendaSectionHeaderService = new AgendaSectionHeaderService(unitOfWork);
            _agendaAgendaItemService = new AgendaAgendaItemService(unitOfWork);
            _agendaReferenceService = new AgendaReferenceService(unitOfWork);
            _agendaActionService = new AgendaActionService(unitOfWork);
            _agendaActionItemService = new AgendaActionItemService(unitOfWork);
            _updateAgendaActionItemDomainModelBuilder = new UpdateAgendaActionItemDomainModelBuilder(unitOfWork, sharePointWebService);
        }

        /// <summary>
        /// Fetch the <see cref="Meeting"/>'s <see cref="Agenda"/> to mange.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>View with Manage Agenda options.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult Manage(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            // Ensure that agenda has been created for the group.
            if (meeting.Agenda == null)
            {
                var newAgenda = new Agenda{ Meeting = meeting };
                GetRepository<Agenda>().Save(newAgenda);
            }

            // Populate view model to return.
            var viewModel = new AgendaViewModel
            {
                Section_Header_Meeting_Number = meeting.Number,
                Section_Header_Meeting_Id = meeting.Id,
                Group_Id = meeting.GroupId,
                Group_Name = meeting.Group.Name,
                MeetingId = id,
                IsAgendaClosedAndAgreed = meeting.Agenda != null && meeting.Agenda.IsClosed,
                CanAgendaBeAgreed = DateTime.UtcNow.Date >= meeting.Start.Date,
                ReportId = meeting.RecordOfMeeting != null ? meeting.RecordOfMeeting.Id : default(int)
            };

            return View(viewModel);
        }

        /// <summary>
        /// We must order by the Section_Order. We populate the "add section header" drop down list using this method.
        /// </summary>
        /// <returns>SectionHeaderItems in JSON format.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "meetingId", ResolverIdSource.MeetingId)]
        public JsonResult GetSectionHeaders(int meetingId)
        {
            var sectionHeaders = GetRepository<AgendaSectionHeader>().Get()
                .Where(headers => headers.Agenda.Meeting.Id == meetingId);
            var FormattedSectionHeaders = new List<GetSectionHeadersViewModel>();

            foreach (var item in sectionHeaders)
            {
                FormattedSectionHeaders.Add(
                    new GetSectionHeadersViewModel
                    {
                        Section_Header_Id = item.Id,
                        Section_Header_Name = item.Name,
                        Position = item.Position,
                    });
            }

            FormattedSectionHeaders = FormattedSectionHeaders
                .OrderBy(x => x.Position)
                .ToList();

            return Json(FormattedSectionHeaders, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// When we want to save a new Section Header in the database, we pass the Section Header object
        /// into this method call.
        /// </summary>
        /// <param name="saveSectionHeader">The new Section Header we want to save in the database.</param>
        /// <returns>
        /// In a JSON representation:
        /// Success = true if the new Section Header was saved without incident in the database (else false).
        /// Exception = null if Success = true. Else, the exception message and validation error(s) otherwise.
        /// </returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Section_Header_Meeting_Id", ResolverIdSource.MeetingId)]
        public JsonResult SaveSectionHeader(AgendaViewModel saveSectionHeader)
        {
            var success = default(bool);
            var exception = default(string);
            var newSectionHeader = default(AgendaSectionHeader);
            var meeting = GetRepository<Meeting>().Get(saveSectionHeader.Section_Header_Meeting_Id);

            try
            {
                newSectionHeader = new AgendaSectionHeader()
                {
                    Name = saveSectionHeader.Section_Header_Name,
                    Position = saveSectionHeader.Section_Header_Position,
                    Agenda = meeting.Agenda
                };

                GetRepository<AgendaSectionHeader>().Save(newSectionHeader);
                success = true; // We were able to save, thus we were successful.
            }
            catch (Exception ex)
            {
                // Would normally catch DbEntityValidationException, though this is proving difficult in testing.
                success = false;
                exception = ex.Message; // Add the error message to the JSON result.
            }

            return Json(
                new { Success = success, Exception = exception, Id = newSectionHeader.Id },
                JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Section_Header_Id", ResolverIdSource.AgendaSectionHeaderId)]
        public JsonResult UpdateSectionHeader(AgendaViewModel saveSectionHeader)
        {
            var success = default(bool);
            var exception = default(string);
            var newSectionHeader = default(AgendaSectionHeader);
            var meeting = GetRepository<Meeting>().Get(saveSectionHeader.Section_Header_Meeting_Id);

            try
            {
                newSectionHeader = new AgendaSectionHeader(saveSectionHeader.Section_Header_Id)
                {
                    Name = saveSectionHeader.Section_Header_Name,
                    Position = saveSectionHeader.Section_Header_Position,
                    Agenda = meeting.Agenda
                };

                GetRepository<AgendaSectionHeader>().Save(newSectionHeader);
                success = true; // We were able to save, thus we were successful.
            }
            catch (Exception ex)
            {
                // Would normally catch DbEntityValidationException, though this is proving difficult in testing.
                success = false;
                exception = ex.Message; // Add the error message to the JSON result.
            }

            return Json(
                new { Success = success, Exception = exception, Selected = saveSectionHeader.Section_Header_Id },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Based on the Section Header Id, we return the pertaining Agenda Items.
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaSectionHeaderId)]
        public JsonResult GetAgendaItems(int Id)
        {
            var agendaItems = GetRepository<AgendaAgendaItem>().Get()
                .Where(agendas => agendas.AgendaSectionHeader.Id == Id);
            var FormattedAgendaItems = new List<GetAgendaItemsViewModel>();

            foreach (var item in agendaItems)
            {
                FormattedAgendaItems.Add(
                    new GetAgendaItemsViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Position = item.Position,
                    });
            }

            FormattedAgendaItems = FormattedAgendaItems
                .OrderBy(x => x.Position)
                .ToList();

            return Json(FormattedAgendaItems, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// When we want to save a new Agenda Item within the database, we pass the correct values in the Agenda Item
        /// object and then attempt to save it within the database.
        /// </summary>
        /// <param name="newAgendaItem">The new Agenda Item that we want to save in the database.</param>
        /// <returns>
        /// In a JSON representation:
        /// Success = true if the new Agenda Item was saved without incident in the database (else false).
        /// Exception = null if Success = true. Else, the exception message and validation message.
        /// </returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "SectionHeaderId", ResolverIdSource.AgendaSectionHeaderId)]
        public JsonResult SaveAgendaItem(AgendaItemSaveViewModel newAgendaItem)
        {
            var success = default(bool);
            var exception = default(string);
            var agendaSectionHeader = GetRepository<AgendaSectionHeader>().Get(newAgendaItem.SectionHeaderId);

            var agendaAgendaItem = new AgendaAgendaItem
            {
                AgendaSectionHeader = agendaSectionHeader,
                Name = newAgendaItem.Name,
                Position = newAgendaItem.Position,
            };

            try
            {
                GetRepository<AgendaAgendaItem>().Save(agendaAgendaItem);
                success = true;
            }
            catch (Exception ex)
            {
                exception = ex.Message; // We don't need to set success to false as this is defaulted to false.
            }

            return Json(
                new { Success = success, Exception = exception, Id = agendaAgendaItem.Id },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Get the next position for the Section Headers.
        /// </summary>
        /// <returns>JSON format containing the <see cref="Position"/> property.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public JsonResult GetNextSectionHeaderPosition(int id)
        {
            var model = GetRepository<AgendaSectionHeader>().Get(s => s.Agenda.Meeting.Id == id);
            var nextPosition = default(int);
            if (model.Count() == 0)
            {
                nextPosition = 1;
            }
            else
            {
                nextPosition = model.Select(sh => sh.Position).Max() + 1;
            }

            return Json(new { Position = nextPosition }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Get the next position for the Agenda Item.
        /// </summary>
        /// <returns>JSON format containing the <see cref="Position"/> property.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaSectionHeaderId)]
        public JsonResult GetNextAgendaItemPosition(int id)
        {
            var model = GetRepository<AgendaAgendaItem>().Get(ai => ai.AgendaSectionHeader.Id == id);
            var nextPosition = default(int);
            if (model.Count() == 0)
            {
                nextPosition = 1;
            }
            else
            {
                nextPosition = model.Select(sh => sh.Position).Max() + 1;
            }

            return Json(new { Position = nextPosition }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="AgendaAgendaItem"/> entities associated with an
        /// <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="agendaSectionHeaderId">Data store ID of the <see cref="AgendaSectionHeader"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaAgendaItem"/> for the <see cref="AgendaSectionHeader"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            "agendaSectionHeaderId",
            ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult AgendaAgendaItemPanel(int agendaSectionHeaderId)
        {
            var viewModel = new AgendaAgendaItemPartialViewModel(
                _agendaSectionHeaderService.Get(agendaSectionHeaderId));
            return PartialView("_AgendaAgendaItemPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="AgendaAgendaItem"/> entities.
        /// </summary>
        /// <param name="agendaItemAId">Id of the first <see cref="AgendaAgendaItem"/> to swap.</param>
        /// <param name="agendaItemBId">Id of the second <see cref="AgendaAgendaItem"/> to swap.</param>
        /// <returns><see cref="AgendaAgendaItemPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemAId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult SwapAgendaAgendaItemPositions(int agendaItemAId, int agendaItemBId)
        {
            var agendaItemA = _agendaAgendaItemService.Get(agendaItemAId);
            var agendaItemB = _agendaAgendaItemService.Get(agendaItemBId);

            _agendaAgendaItemService.SwapPositions(agendaItemA, agendaItemB);

            return AgendaAgendaItemPanel(agendaItemA.AgendaSectionHeader.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="agendaSectionHeaderId">
        /// ID of the <see cref="AgendaSectionHeader"/> to raise the <see cref="AgendaAgendaItem"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaAgendaItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaSectionHeaderId", ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult NewAgendaAgendaItemModal(int agendaSectionHeaderId)
        {
            var viewModel = new NewAgendaAgendaItemViewModelBuilder(UnitOfWork)
                .SetAgendaSectionHeader(_agendaSectionHeaderService.Get(agendaSectionHeaderId))
                .Build();
            return PartialView("_NewAgendaAgendaItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaSectionHeaderId", ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult NewAgendaAgendaItemModal(NewAgendaAgendaItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newAgendaAgendaItem = new NewAgendaAgendaItemDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaAgendaItemService.Save(newAgendaAgendaItem);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewAgendaAgendaItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaAgendaItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaAgendaItem"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="AgendaAgendaItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult UpdateAgendaAgendaItemModal(int id)
        {
            var viewModel = new UpdateAgendaAgendaItemViewModel(_agendaAgendaItemService.Get(id));
            return PartialView("_UpdateAgendaAgendaItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(UpdateAgendaAgendaItemViewModel.Id),
            ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult UpdateAgendaAgendaItemModal(UpdateAgendaAgendaItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingAgendaAgendaItem = new UpdateAgendaAgendaItemDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaAgendaItemService.Save(updatingAgendaAgendaItem);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateAgendaAgendaItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaAgendaItem"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="AgendaAgendaItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult DeleteAgendaAgendaItemModal(int id)
        {
            var viewModel = new DeleteAgendaAgendaItemViewModel(_agendaAgendaItemService.Get(id));
            return PartialView("_DeleteAgendaAgendaItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult DeleteAgendaAgendaItemModal(DeleteAgendaAgendaItemViewModel viewModel)
        {
            _agendaAgendaItemService.Delete(_agendaAgendaItemService.Get(viewModel.Id));
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="AgendaReference"/> entities associated with a
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaReference"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaReferencePanel(int agendaAgendaItemId)
        {
            var viewModel = new AgendaReferencePartialViewModel(_agendaAgendaItemService.Get(agendaAgendaItemId));
            return PartialView("_AgendaReferencePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="AgendaReference"/> entities.
        /// </summary>
        /// <param name="referenceAId">Id of the first <see cref="AgendaAction"/> to swap.</param>
        /// <param name="referenceBId">Id of the second <see cref="AgendaAction"/> to swap.</param>
        /// <returns><see cref="AgendaReferencePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "referenceAId", ResolverIdSource.AgendaReferenceId)]
        public PartialViewResult SwapAgendaReferencePositions(int referenceAId, int referenceBId)
        {
            var referenceA = _agendaReferenceService.Get(referenceAId);
            var referenceB = _agendaReferenceService.Get(referenceBId);

            _agendaReferenceService.SwapPositions(referenceA, referenceB);

            return AgendaReferencePanel(referenceA.AgendaAgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaReference"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">
        /// ID of the <see cref="AgendaAgendaItem"/> to raise the <see cref="AgendaReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult NewAgendaReferenceModal(int agendaAgendaItemId)
        {
            var viewModel = new NewAgendaReferenceViewModelBuilder(UnitOfWork)
                .SetAgendaAgendaItem(_agendaAgendaItemService.Get(agendaAgendaItemId))
                .Build();
            return PartialView("_NewAgendaReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="AgendaReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaAgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult NewAgendaReferenceModal(NewAgendaReferenceViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newAgendaReference = new NewAgendaReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaReferenceService.Save(newAgendaReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewAgendaReferenceViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaReferenceModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a reference.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be referenced.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, nameof(ReferenceableRevisionQueryModel.ContainingEntityId), ResolverIdSource.AgendaAgendaItemId)]
        public ActionResult GetReferenceableRevisions(ReferenceableRevisionQueryModel query)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    result = Json(_agendaReferenceService.GetReferenceableRevisions(group, documentType)
                        .Select(revision => new ReferenceableRevisionModel(revision))
                        .OrderBy(model => model.DocumentNumberForRevision));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="AgendaReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaReference"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="AgendaReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaReferenceId)]
        public PartialViewResult DeleteAgendaReferenceModal(int id)
        {
            var viewModel = new DeleteAgendaReferenceViewModel(_agendaReferenceService.Get(id));
            return PartialView("_DeleteAgendaReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="AgendaReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaReferenceId)]
        public PartialViewResult DeleteAgendaReferenceModal(DeleteAgendaReferenceViewModel viewModel)
        {
            _agendaReferenceService.Delete(_agendaReferenceService.Get(viewModel.Id));
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="AgendaActionItem"/> entities associated with a
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaActionItem"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaActionItemPanel(int agendaAgendaItemId)
        {
            var viewModel = new AgendaActionItemPartialViewModel(_agendaAgendaItemService.Get(agendaAgendaItemId));
            return PartialView("_AgendaActionItemPanelPartial", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="AgendaActionItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaActionItem"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="AgendaActionItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult UpdateAgendaActionItemModal(int id)
        {
            var viewModel = new UpdateAgendaActionItemViewModelBuilder(UnitOfWork)
                .SetActionItem(_agendaActionItemService.Get(id))
                .Build();

            return PartialView("_UpdateAgendaActionItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="AgendaActionItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult UpdateAgendaActionItemModal(UpdateAgendaActionItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingAgendaActionItem = _updateAgendaActionItemDomainModelBuilder
                    .SetViewModel(viewModel)
                    .Build();
                _agendaActionItemService.Save(updatingAgendaActionItem);
            }
            catch (ModelInvalidException exception)
            {
                viewModel = new UpdateAgendaActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateAgendaActionItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="AgendaActionItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaActionItem"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="AgendaActionItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult DeleteAgendaActionItemModal(int id)
        {
            var viewModel = new DeleteAgendaActionItemViewModel(_agendaActionItemService.Get(id));
            return PartialView("_DeleteAgendaActionItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="AgendaActionItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult DeleteAgendaActionItemModal(DeleteAgendaActionItemViewModel viewModel)
        {
            _agendaActionItemService.Delete(_agendaActionItemService.Get(viewModel.Id));
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="AgendaAction"/> entities associated with a
        /// <see cref="AgendaAgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaAction"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaActionPanel(int agendaAgendaItemId)
        {
            var viewModel = new AgendaActionPartialViewModel(_agendaAgendaItemService.Get(agendaAgendaItemId));
            return PartialView("_AgendaActionPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="AgendaAction"/> entities.
        /// </summary>
        /// <param name="actionAId">Id of the first <see cref="AgendaAction"/> to swap.</param>
        /// <param name="actionBId">Id of the second <see cref="AgendaAction"/> to swap.</param>
        /// <returns><see cref="AgendaActionPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "actionAId", ResolverIdSource.BaseActionId)]
        public PartialViewResult SwapAgendaActionPositions(int actionAId, int actionBId)
        {
            var actionA = _agendaActionService.Get(actionAId);
            var actionB = _agendaActionService.Get(actionBId);

            _agendaActionService.SwapPositions(actionA, actionB);

            return AgendaActionPanel(actionA.AgendaAgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="agendaItemId">
        /// ID of the <see cref="AgendaAgendaItem"/> to raise the <see cref="AgendaAction"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult NewAgendaActionModal(int agendaItemId)
        {
            var viewModel = new NewAgendaActionViewModel(_agendaAgendaItemService.Get(agendaItemId));
            return PartialView("_NewAgendaActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult NewAgendaActionModal(NewAgendaActionViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newAgendaAction = new NewAgendaActionDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaActionService.Save(newAgendaAction);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaActionModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaAction"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="AgendaAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult UpdateAgendaActionModal(int id)
        {
            var viewModel = new UpdateAgendaActionViewModel(_agendaActionService.Get(id));
            return PartialView("_UpdateAgendaActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionId)]
        public PartialViewResult UpdateAgendaActionModal(UpdateAgendaActionViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingAgendaAction = new UpdateAgendaActionDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaActionService.Save(updatingAgendaAction);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateAgendaActionModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaAction"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="AgendaAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult DeleteAgendaActionModal(int id)
        {
            var viewModel = new DeleteAgendaActionViewModel(_agendaActionService.Get(id));
            return PartialView("_DeleteAgendaActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionId)]
        public PartialViewResult DeleteAgendaActionModal(DeleteAgendaActionViewModel viewModel)
        {
            _agendaActionService.Delete(_agendaActionService.Get(viewModel.Id));
            return default(PartialViewResult);
        }

        /// <summary>
        /// Allows for an existing Agenda Item to be updated.
        /// </summary>
        /// <param name="updatedAgendaItem">The values passed in from the view.</param>
        /// <returns>A JSON object representation with information on the success of the update operation.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public JsonResult UpdateAgendaItems(AgendaItemSaveViewModel updatedAgendaItem)
        {
            var success = default(bool);
            var exception = default(string);
            var agendaAgendaItem = default(AgendaAgendaItem);
            var agendaSectionHeader = GetRepository<AgendaSectionHeader>().Get(updatedAgendaItem.SectionHeaderId);

            try
            {
                agendaAgendaItem = new AgendaAgendaItem(updatedAgendaItem.AgendaItemId)
                {
                    Name = updatedAgendaItem.Name,
                    Position = updatedAgendaItem.Position,
                    AgendaSectionHeader = agendaSectionHeader
                };

                GetRepository<AgendaAgendaItem>().Save(agendaAgendaItem);
                success = true; // We were able to save, thus we were successful.
            }
            catch (Exception ex)
            {
                // Would normally catch DbEntityValidationException, though this is proving difficult in testing.
                success = false;
                exception = ex.Message; // Add the error message to the JSON result.
            }

            return Json(
                new { Success = success, Exception = exception, Selected = updatedAgendaItem.AgendaItemId },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Calling this method with a Section Header Id will cause that Section
        /// Header to be deleted by means of setting the Archive to true.
        /// This affects the GET method which means that the item is actually soft deleted
        /// i.e still exists in the database but is ignored by the GET method.
        /// </summary>
        /// <param name="Id">The Id of the Section Header that you want to delete.</param>
        /// <returns>A JSON result containing whether the action was successful or not.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaSectionHeaderId)]
        public JsonResult DeleteSectionHeader(int Id)
        {
            var success = default(bool);
            var exception = default(string);

            try
            {
                GetRepository<AgendaSectionHeader>().Delete(Id);
                success = true; // We were able to save, thus we were successful.
            }
            catch (Exception ex)
            {
                // Would normally catch DbEntityValidationException, though this is proving difficult in testing.
                success = false;
                exception = ex.Message; // Add the error message to the JSON result.
            }

            return Json(new { Success = success, Exception = exception }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Calling this method with an Agenda Id will cause that Agenda to be deleted.
        /// </summary>
        /// <param name="Id">The Id of the Agenda that we want to delete.</param>
        /// <returns>A JSON result containing whether the action was successful or not.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaAgendaItemId)]
        public JsonResult DeleteAgendaItem(int Id)
        {
            var success = default(bool);
            var exception = default(string);

            try
            {
                GetRepository<AgendaAgendaItem>().Delete(Id);
                success = true;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }

            return Json(new { Success = success, Exception = exception }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// View for agreeing the <see cref="Agenda"/>.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to agree the <see cref="Agenda"/> for.</param>
        /// <returns>The view model for agreeing the <see cref="Agenda"/>.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ViewResult AgreeAgenda(int id)
        {
            var model = new AgreeAgendaViewModel { MeetingId = id };
            return View("AgreeAgenda", model);
        }

        /// <summary>
        /// Creates the new record for the meeting.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to create the report for.</param>
        /// <returns>The same view if the model state is not valid. Success view is it is.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ActionResult CreateReport(int id)
        {
            var returnValue = default(ActionResult);

            // Fetch the meeting and ensure that it has started.
            var meeting = GetRepository<Meeting>().Get(id);
            if (DateTime.UtcNow.Date >= meeting.Start.Date)
            {
                // Check that the agenda has not been closed.
                if (meeting.Agenda.IsClosed == false)
                {
                    // Create a new record for the meeting.
                    CreateRecordOfMeeting(meeting);

                    // Update agenda to indicate that it has been closed.
                    var agenda = meeting.Agenda;
                    agenda.IsClosed = true;
                    GetRepository<Agenda>().Save(agenda);
                }

                returnValue = RedirectToAction("Index", "Report", new { id = meeting.RecordOfMeeting.Id });
            }
            else
            {
                returnValue = RedirectToAction("Manage", "Agenda", new { id = id });
            }

            return returnValue;
        }

        /// <summary>
        /// Creates the new <see cref="Record"/> for the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        private void CreateRecordOfMeeting(Meeting meeting)
        {
            // Create record for the meeting.
            var record = new Record { Meeting = meeting };
            GetRepository<Record>().Save(record);

            // For each agenda section header...
            foreach (var agendaSectionHeader in meeting.Agenda.AgendaSectionHeaders)
            {
                // Create the record section header (that carries out the agenda section header).
                var recordSectionHeader = new RecordSectionHeader
                {
                    Record = record,
                    Name = agendaSectionHeader.Name,
                    Position = agendaSectionHeader.Position
                };
                GetRepository<RecordSectionHeader>().Save(recordSectionHeader);

                // For each agenda agenda item...
                foreach (var agendaAgendaItem in agendaSectionHeader.AgendaAgendaItems)
                {
                    // Create the record agenda item (that carries out the agenda agenda item).
                    var recordAgendaItem = new RecordAgendaItem
                    {
                        RecordSectionHeader = recordSectionHeader,
                        Name = agendaAgendaItem.Name,
                        Position = agendaAgendaItem.Position
                    };
                    GetRepository<RecordAgendaItem>().Save(recordAgendaItem);

                    // For each agenda reference...
                    foreach (var agendaReference in agendaAgendaItem.AgendaReferences
                        .OrderBy(agendaReference => agendaReference.Position))
                    {
                        // Create the record reference (that carries out the agenda reference).
                        var recordReference = new RecordReference
                        {
                            RecordAgendaItem = recordAgendaItem,
                            Position = agendaReference.Position,
                            Revision = agendaReference.Revision,
                            CarriedOverFrom = agendaReference
                        };
                        GetRepository<RecordReference>().Save(recordReference);
                    }

                    // For each agenda action...
                    foreach (var agendaAction in agendaAgendaItem.AgendaActions
                        .OrderBy(agendaAction => agendaAction.Position))
                    {
                        // Create the record action (that carries out the agenda action).
                        var recordAction = new RecordAction
                        {
                            RecordAgendaItem = recordAgendaItem,
                            Position = agendaAction.Position,
                            Description = agendaAction.Description,
                            CarriedOverFrom = agendaAction
                        };
                        GetRepository<RecordAction>().Save(recordAction);

                        // If action exists as it was raised by a previous action item, create the action item as well.
                        if (agendaAction.AgendaActionItem != null)
                        {
                            CreateRecordActionItem(recordAgendaItem, recordAction, agendaAction.AgendaActionItem);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Creates a <see cref="RecordActionItem"/> for the <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="RecordAgendaItem"/> to associate the item to.</param>
        /// <param name="recordAction">The <see cref="RecordAction"/> to associate the item to.</param>
        /// <param name="agendaActionItem">The <see cref="AgendaActionItem"/> to use.</param>
        private void CreateRecordActionItem(RecordAgendaItem recordAgendaItem, RecordAction recordAction, AgendaActionItem agendaActionItem)
        {
            // Create the base item and set properties.
            var recordActionItem = new RecordActionItem
            {
                RecordAgendaItem = recordAgendaItem,
                RecordAction = recordAction,
                CarriedOverFrom = agendaActionItem,
                Number = agendaActionItem.Number,
                Description = agendaActionItem.Description,
                Deadline = agendaActionItem.Deadline,
                SilenceProcedure = agendaActionItem.SilenceProcedure,
                IncludeAllActionees = agendaActionItem.IncludeAllActionees
            };

            // Copy any explicitly included actionees if include all is false.
            if (agendaActionItem.IncludeAllActionees == false)
            {
                foreach (var explicitlyIncludedActionee in agendaActionItem.ExplicitlyIncludedActionees)
                {
                    recordActionItem.ExplictlyIncludeActionee(explicitlyIncludedActionee);
                }
            }

            // Copy self exempt actionees.
            foreach (var selfExemptActionee in agendaActionItem.SelfExemptedActionees)
            {
                recordActionItem.SelfExemptActionee(selfExemptActionee);
            }

            // Save the action item.
            GetRepository<RecordActionItem>().Save(recordActionItem);

            // Set the action to state that this action item raised it, then save it.
            recordAction.RecordActionItem = recordActionItem;
            GetRepository<RecordAction>().Save(recordAction);
        }
    }
}
