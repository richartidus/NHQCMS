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
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.PanelPartial;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    public class AgendaController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaItem"/> entities.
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
            _agendaAgendaItemService = new AgendaAgendaItemService(unitOfWork);
            _agendaReferenceService = new AgendaReferenceService(unitOfWork);
            _agendaActionService = new AgendaActionService(unitOfWork);
            _agendaActionItemService = new AgendaActionItemService(unitOfWork);
            _updateAgendaActionItemDomainModelBuilder = new UpdateAgendaActionItemDomainModelBuilder(unitOfWork, sharePointWebService);
        }

        /// <summary>
        /// Given a Meeting Id, we return the matching Agenda for the Meeting.
        /// </summary>
        /// <returns>View with Manage Agenda options.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult Manage(int id)
        {
            var meetingForGroup = GetRepository<Meeting>().Get(id);

            CreateAgendaReport(id);

            var viewModel = new AgendaViewModel
            {
                Section_Header_Meeting_Number = meetingForGroup.Number,
                Section_Header_Meeting_Id = meetingForGroup.Id,
                Group_Id = meetingForGroup.GroupId,
                Group_Name = meetingForGroup.Group.Name,
                MeetingId = id,
                IsAgendaClosedAndAgreed = meetingForGroup.Agenda != null && meetingForGroup.Agenda.IsClosed,
                CanAgendaBeAgreed = DateTime.UtcNow.Date >= meetingForGroup.Start.Date,
                ReportId = GetReportIdFromMeetingId(id)
            };
            return View(viewModel);
        }

        /// <summary>
        /// If a report does not exist for the Meeting, create one.
        /// </summary>
        private void CreateAgendaReport(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);
            if (meeting.Agenda == null)
            {
                var newAgenda = new Agenda
                {
                    Meeting = GetRepository<Meeting>().Get(id)
                };
                GetRepository<Agenda>().Save(newAgenda);
            }
        }

        /// <summary>
        /// Fetches the Report Id for a given meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        private int GetReportIdFromMeetingId(int meetingId)
        {
            var returnable = default(int);
            returnable = GetRepository<Report>()
                .Get(rr => rr.Meeting.Id == meetingId)
                .Select(rr => rr.Id)
                .FirstOrDefault();
            return returnable;
        }

        /// <summary>
        /// We must order by the Section_Order. We populate the "add section header" drop down list using this method.
        /// </summary>
        /// <returns>SectionHeaderItems in JSON format.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "meetingId", ResolverIdSource.MeetingId)]
        public JsonResult GetSectionHeaders(int meetingId)
        {
            var sectionHeaders = GetRepository<SectionHeader>().Get()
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
            var newSectionHeader = default(SectionHeader);
            var meeting = GetRepository<Meeting>().Get(saveSectionHeader.Section_Header_Meeting_Id);

            try
            {
                newSectionHeader = new SectionHeader()
                {
                    Name = saveSectionHeader.Section_Header_Name,
                    Position = saveSectionHeader.Section_Header_Position,
                    Agenda = meeting.Agenda
                };

                GetRepository<SectionHeader>().Save(newSectionHeader);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Section_Header_Id", ResolverIdSource.SectionHeaderId)]
        public JsonResult UpdateSectionHeader(AgendaViewModel saveSectionHeader)
        {
            var success = default(bool);
            var exception = default(string);
            var newSectionHeader = default(SectionHeader);
            var meeting = GetRepository<Meeting>().Get(saveSectionHeader.Section_Header_Meeting_Id);

            try
            {
                newSectionHeader = new SectionHeader(saveSectionHeader.Section_Header_Id)
                {
                    Name = saveSectionHeader.Section_Header_Name,
                    Position = saveSectionHeader.Section_Header_Position,
                    Agenda = meeting.Agenda
                };

                GetRepository<SectionHeader>().Save(newSectionHeader);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.SectionHeaderId)]
        public JsonResult GetAgendaItems(int Id)
        {
            var agendaItems = GetRepository<AgendaItem>().Get()
                .Where(agendas => agendas.SectionHeaderId == Id);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "SectionHeaderId", ResolverIdSource.SectionHeaderId)]
        public JsonResult SaveAgendaItem(AgendaItemSaveViewModel newAgendaItem)
        {
            var success = default(bool);
            var exception = default(string);

            var agendaItem = new AgendaItem
            {
                SectionHeaderId = newAgendaItem.SectionHeaderId,
                Name = newAgendaItem.Name,
                Position = newAgendaItem.Position,
            };

            try
            {
                GetRepository<AgendaItem>().Save(agendaItem);
                success = true;
            }
            catch (Exception ex)
            {
                exception = ex.Message; // We don't need to set success to false as this is defaulted to false.
            }

            return Json(
                new { Success = success, Exception = exception, Id = agendaItem.Id },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Get the next position for the Section Headers.
        /// </summary>
        /// <returns>JSON format containing the <see cref="Position"/> property.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public JsonResult GetNextSectionHeaderPosition(int id)
        {
            var model = GetRepository<SectionHeader>().Get(s => s.Agenda.Meeting.Id == id);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.SectionHeaderId)]
        public JsonResult GetNextAgendaItemPosition(int id)
        {
            var model = GetRepository<AgendaItem>().Get(ai => ai.SectionHeaderId == id);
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
        /// Gets the partial panel used to display <see cref="AgendaReference"/> entities associated with a
        /// <see cref="AgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaReference"/> for the <see cref="AgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaItemId)]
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

            _agendaReferenceService.PositionalEntityService.SwapPositions(referenceA, referenceB);

            return AgendaReferencePanel(referenceA.AgendaAgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaReference"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">
        /// ID of the <see cref="AgendaItem"/> to raise the <see cref="AgendaReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaItemId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaAgendaItemId", ResolverIdSource.AgendaItemId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.AgendaItemId)]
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
        /// <see cref="AgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaActionItem"/> for the <see cref="AgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaItemId)]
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
        /// <see cref="AgendaItem"/>.
        /// </summary>
        /// <param name="agendaAgendaItemId">Data store ID of the <see cref="AgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaAction"/> for the <see cref="AgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaAgendaItemId", ResolverIdSource.AgendaItemId)]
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

            _agendaActionService.PositionalEntityService.SwapPositions(actionA, actionB);

            return AgendaActionPanel(actionA.AgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="agendaItemId">
        /// ID of the <see cref="AgendaItem"/> to raise the <see cref="AgendaAction"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.AgendaItemId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.AgendaItemId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.AgendaItemId)]
        public JsonResult UpdateAgendaItems(AgendaItemSaveViewModel updatedAgendaItem)
        {
            var success = default(bool);
            var exception = default(string);
            var newSectionHeader = default(AgendaItem);

            try
            {
                newSectionHeader = new AgendaItem(updatedAgendaItem.AgendaItemId)
                {
                    Name = updatedAgendaItem.Name,
                    Position = updatedAgendaItem.Position,
                    SectionHeaderId = updatedAgendaItem.SectionHeaderId
                };

                GetRepository<AgendaItem>().Save(newSectionHeader);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.SectionHeaderId)]
        public JsonResult DeleteSectionHeader(int Id)
        {
            var success = default(bool);
            var exception = default(string);

            try
            {
                GetRepository<SectionHeader>().Delete(Id);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.AgendaItemId)]
        public JsonResult DeleteAgendaItem(int Id)
        {
            var success = default(bool);
            var exception = default(string);

            try
            {
                GetRepository<AgendaItem>().Delete(Id);
                success = true;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }

            return Json(new { Success = success, Exception = exception }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Populate and save a report object within the database
        /// </summary>
        /// <param name="report">Report object to populate and save</param>
        private void PopulateReport(Report report)
        {
            var agendaSectionHeaders = GetRepository<SectionHeader>()
                .Get(sh => sh.Agenda.Meeting.Id == report.Meeting.Id);
            var sectionHeaders = PopulateSectionHeaders(agendaSectionHeaders, report.Id);
            report.ReportSectionHeaders = sectionHeaders.ToList();
            GetRepository<Report>().Save(report);
        }

        private IEnumerable<ReportSectionHeader> PopulateSectionHeaders(
            IEnumerable<SectionHeader> agendaSectionHeaders,
            int reportId)
        {
            var sectionHeaders = new List<ReportSectionHeader>();
            foreach (var sectionHeader in agendaSectionHeaders)
            {
                var agendaItems = GetRepository<AgendaItem>()
                    .Get(ai => ai.SectionHeaderId == sectionHeader.Id);

                sectionHeaders.Add(
                    new ReportSectionHeader
                    {
                        Name = sectionHeader.Name,
                        Position = sectionHeader.Position,
                        ReportId = reportId,
                        ReportAgendaItems = ConvertAgendaItemsToRecordOfMeetingItems(agendaItems).ToList(),
                        AddToNextAgenda = true
                    });
            }

            return sectionHeaders;
        }

        private IEnumerable<ReportAgendaItem> ConvertAgendaItemsToRecordOfMeetingItems(
            IEnumerable<AgendaItem> agendaItems)
        {
            var reportAgendaItems = new List<ReportAgendaItem>();
            foreach (var agendaItem in agendaItems)
            {
                var agendaReferences = GetRepository<AgendaReference>()
                    .Get(r => r.AgendaAgendaItem.Id == agendaItem.Id);

                var agendaActions = GetRepository<AgendaAction>()
                    .Get(a => a.AgendaItem.Id == agendaItem.Id);

                var reportAgendaItem = new ReportAgendaItem
                {
                    Name = agendaItem.Name,
                    Position = agendaItem.Position,
                    ReportReferences = PopulateReferences(agendaReferences).ToList(),
                    ReportActions = PopulateActions(agendaActions).ToList(),
                    RecordActionItems = ConvertToRecordActionItems(agendaItem.AgendaActionItems),
                    AddToNextAgenda = true,
                    AgendaItemId = agendaItem.Id,
                };

                reportAgendaItems.Add(reportAgendaItem);
            }

            return reportAgendaItems;
        }

        /// <summary>
        /// Converts <see cref="AgendaActionItem"/>s to <see cref="RecordActionItem"/>s.
        /// </summary>
        /// <param name="agendaActionItems">The items to convert from.</param>
        /// <returns>Converted items.</returns>
        private ICollection<RecordActionItem> ConvertToRecordActionItems(IEnumerable<AgendaActionItem> agendaActionItems)
        {
            var convertedRecordActionItems = new List<RecordActionItem>();

            foreach (var agendaActionItem in agendaActionItems)
            {
                var convertedRecordActionItem = new RecordActionItem
                {
                    CarriedOverFrom = agendaActionItem,
                    Number = agendaActionItem.Number,
                    Action = agendaActionItem.Action,
                    Deadline = agendaActionItem.Deadline,
                    SilentProcedure = agendaActionItem.SilentProcedure,
                    IncludeAllActionees = agendaActionItem.IncludeAllActionees
                };

                // Copy any explicitly included actionees if include all is false.
                if (agendaActionItem.IncludeAllActionees == false)
                {
                    foreach (var explicitlyIncludedActionee in agendaActionItem.ExplicitlyIncludedActionees)
                    {
                        convertedRecordActionItem.ExplictlyIncludeActionee(explicitlyIncludedActionee);
                    }
                }

                // Copy self exempt actionees.
                foreach (var selfExemptActionee in agendaActionItem.SelfExemptedActionees)
                {
                    convertedRecordActionItem.SelfExemptActionee(selfExemptActionee);
                }

                convertedRecordActionItems.Add(convertedRecordActionItem);
            }

            return convertedRecordActionItems;
        }

        private IEnumerable<RecordReference> PopulateReferences(IEnumerable<AgendaReference> agendaReferences)
        {
            var reportAgendaReferences = new List<RecordReference>();
            foreach (var reference in agendaReferences)
            {
                reportAgendaReferences.Add(
                    new RecordReference
                    {
                        Revision = reference.Revision,
                        Position = reference.Position
                    });
            }

            return reportAgendaReferences;
        }

        private IEnumerable<RecordAction> PopulateActions(IEnumerable<AgendaAction> agendaActions)
        {
            var reportAgendaActions = new List<RecordAction>();
            foreach (var action in agendaActions)
            {
                reportAgendaActions.Add(
                    new RecordAction
                    {
                        Description = action.Description,
                        Position = action.Position,
                        Status = DiscussionStatus.NotDiscussed
                    });
            }

            return reportAgendaActions;
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ViewResult AgreeAgenda(int id)
        {
            var model = new AgreeAgendaViewModel
            {
                MeetingId = id
            };
            return View("AgreeAgenda", model);
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        [HttpGet]
        public ActionResult CreateReport(int id)
        {
            var returnValue = default(ActionResult);
            var meeting = GetRepository<Meeting>().Get(id);
            if (DateTime.UtcNow.Date >= meeting.Start.Date)
            {
                var reportId = default(int);
                if (meeting.Agenda.IsClosed)
                {
                    reportId = GetReportIdFromMeetingId(id);
                }
                else
                {
                    var agenda = meeting.Agenda;
                    agenda.IsClosed = true;
                    GetRepository<Agenda>().Save(agenda);

                    var report = new Report();
                    report.Meeting = meeting;
                    GetRepository<Report>().Save(report);
                    PopulateReport(report);
                    reportId = report.Id;
                }

                returnValue = RedirectToAction("Index", "Report", new { id = reportId });
            }
            else
            {
                returnValue = RedirectToAction("Manage", "Agenda", new { id = id });
            }

            return returnValue;
        }
    }
}
