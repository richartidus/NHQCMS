using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.CommentModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.CommentModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.UpdateModal;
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
    /// <summary>
    /// Controller for managing requests to view and manipulate a Meeting Report.
    /// </summary>
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    public class ReportController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="ReportAgendaItem"/> entities.
        /// </summary>
        private readonly ReportAgendaItemService _reportAgendaItemService;

        /// <summary>
        /// Service to use when working with <see cref="RecordReference"/> entities.
        /// </summary>
        private readonly RecordReferenceService _recordReferenceService;

        /// <summary>
        /// Service to use when working with <see cref="RecordAction"/> entities.
        /// </summary>
        private readonly RecordActionService _recordActionService;

        /// <summary>
        /// Service to use when working with <see cref="RecordActionItem"/> entities.
        /// </summary>
        private readonly RecordActionItemService _recordActionItemService;

        /// <summary>
        /// Builder for new <see cref="RecordActionItem"/>s.
        /// </summary>
        private readonly NewRecordActionItemDomainModelBuilder _newRecordActionItemDomainModelBuilder;

        /// <summary>
        /// Builder for exisiting <see cref="RecordActionItem"/>s.
        /// </summary>
        private readonly UpdateRecordActionItemDomainModelBuilder _updateRecordActionItemDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public ReportController(ILogger logger, UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _reportAgendaItemService = new ReportAgendaItemService(unitOfWork);
            _recordReferenceService = new RecordReferenceService(unitOfWork);
            _recordActionService = new RecordActionService(unitOfWork);
            _recordActionItemService = new RecordActionItemService(unitOfWork);
            _newRecordActionItemDomainModelBuilder = new NewRecordActionItemDomainModelBuilder(UnitOfWork, sharePointWebService);
            _updateRecordActionItemDomainModelBuilder = new UpdateRecordActionItemDomainModelBuilder(UnitOfWork, sharePointWebService);
        }

        /// <summary>
        /// Gets the Report for editing based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="id">Meeting Id.</param>
        /// <returns>View for editing the Report.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ActionResult EditReportForMeeting(int id)
        {
            var report = GetRepository<Report>()
                .Get(r => r.Meeting.Id == id)
                .FirstOrDefault();
            return RedirectToAction("Index", new { id = report.Id });
        }

        /// <summary>
        /// Navigate to /Report to get the default Index result.
        /// </summary>
        /// <returns> Returns the Report's Index.cshtml view.</returns>
        [GroupSideBar("id", ResolverIdSource.ReportId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.ReportId)]
        public ActionResult Index(int id)
        {
            var report = GetRepository<Report>().Get(id);
            var groupId = report.Meeting.GroupId;
            var meetingId = report.Meeting.Id;
            var viewModel = new ReportViewModel
            {
                Id = id,
                GroupId = groupId,
                MeetingId = meetingId
            };
            return View(viewModel);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordReference"/> entities associated with a
        /// <see cref="ReportAgendaItem"/>.
        /// </summary>
        /// <param name="recordAgendaItemId">Data store ID of the <see cref="ReportAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordReference"/> for the <see cref="ReportAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult RecordReferencePanel(int recordAgendaItemId)
        {
            var viewModel = new RecordReferencePartialViewModel(_reportAgendaItemService.Get(recordAgendaItemId));
            return PartialView("_RecordReferencePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="RecordReference"/> entities.
        /// </summary>
        /// <param name="referenceAId">Id of the first <see cref="RecordReference"/> to swap.</param>
        /// <param name="referenceBId">Id of the second <see cref="RecordReference"/> to swap.</param>
        /// <returns><see cref="RecordReferencePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "referenceAId", ResolverIdSource.ReportReferenceId)]
        public PartialViewResult SwapRecordReferencePositions(int referenceAId, int referenceBId)
        {
            var referenceA = _recordReferenceService.Get(referenceAId);
            var referenceB = _recordReferenceService.Get(referenceBId);

            _recordReferenceService.SwapPositions(referenceA, referenceB);

            return RecordReferencePanel(referenceA.RecordAgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="recordAgendaItemId">
        /// ID of the <see cref="ReportAgendaItem"/> to raise the <see cref="RecordReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordReferenceModal(int recordAgendaItemId)
        {
            var viewModel = new NewRecordReferenceViewModelBuilder(UnitOfWork)
                .SetRecordAgendaItem(_reportAgendaItemService.Get(recordAgendaItemId))
                .Build();
            return PartialView("_NewRecordReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "RecordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordReferenceModal(NewRecordReferenceViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordReference = new NewRecordReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordReferenceService.Save(newRecordReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewRecordReferenceViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordReferenceModal", viewModel);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public ActionResult GetReferenceableRevisions(ReferenceableRevisionQueryModel query)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    result = Json(_recordReferenceService.GetReferenceableRevisions(group, documentType)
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
        /// Gets the modal contents for commenting on a <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordReference"/> to comment on.</param>
        /// <returns>Modal contents with form to comment on a <see cref="RecordReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportReferenceId)]
        public PartialViewResult CommentRecordReferenceModal(int id)
        {
            var viewModel = new CommentRecordReferenceViewModel(_recordReferenceService.Get(id));
            return PartialView("_CommentRecordReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the reference and comment.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportReferenceId)]
        public PartialViewResult CommentRecordReferenceModal(CommentRecordReferenceViewModel viewModel)
        {
            var result = default(PartialViewResult);
            var referenceToComment = _recordReferenceService.Get(viewModel.Id);

            try
            {
                referenceToComment.Comments = viewModel.Comments;
                _recordReferenceService.Save(referenceToComment);
            }
            catch (ModelInvalidException exception)
            {
                viewModel = new CommentRecordReferenceViewModel(referenceToComment);
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_CommentRecordReferenceModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordReference"/> to update.</param>
        /// <returns>Modal contents with form to update a <see cref="RecordReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportReferenceId)]
        public PartialViewResult UpdateRecordReferenceModal(int id)
        {
            var viewModel = new UpdateRecordReferenceViewModel(_recordReferenceService.Get(id));
            return PartialView("_UpdateRecordReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update a <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportReferenceId)]
        public PartialViewResult UpdateRecordReferenceModal(UpdateRecordReferenceViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingRecordReference = new UpdateRecordReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordReferenceService.Save(updatingRecordReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordReferenceModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordActionItem"/> entities associated with a
        /// <see cref="ReportAgendaItem"/>.
        /// </summary>
        /// <param name="reportAgendaItemId">Data store ID of the <see cref="ReportAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordActionItem"/> for the <see cref="ReportAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "reportAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult RecordActionItemPanel(int reportAgendaItemId)
        {
            var viewModel = new RecordActionItemPartialViewModel(
                _reportAgendaItemService.Get(reportAgendaItemId));

            return PartialView("_RecordActionItemPanelPartial", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="reportAgendaItemId">
        /// ID of the <see cref="ReportAgendaItem"/> to raise the <see cref="RecordActionItem"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordActionItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "reportAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordActionItemModal(int reportAgendaItemId)
        {
            var viewModel = new NewRecordActionItemViewModelBuilder(UnitOfWork)
                .SetReportAgendaItem(_reportAgendaItemService.Get(reportAgendaItemId))
                .Build();

            return PartialView("_NewRecordActionItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "ReportAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordActionItemModal(NewRecordActionItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordActionItem = _newRecordActionItemDomainModelBuilder
                    .SetViewModel(viewModel)
                    .Build();
                _recordActionItemService.Save(newRecordActionItem);
            }
            catch (ModelInvalidException exception)
            {
                viewModel = new NewRecordActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordActionItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an existing <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordActionItem"/> to update.</param>
        /// <returns>Modal contents with form to update an existing <see cref="RecordActionItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult UpdateRecordActionItemModal(int id)
        {
            var viewModel = new UpdateRecordActionItemViewModelBuilder(UnitOfWork)
                .SetActionItem(_recordActionItemService.Get(id))
                .Build();

            return PartialView("_UpdateRecordActionItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult UpdateRecordActionItemModal(UpdateRecordActionItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingRecordActionItem = _updateRecordActionItemDomainModelBuilder
                    .SetViewModel(viewModel)
                    .Build();
                _recordActionItemService.Save(updatingRecordActionItem);
            }
            catch (ModelInvalidException exception)
            {
                viewModel = new UpdateRecordActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordActionItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Processes a request to update the <see cref="RecordActionItem.Status"/> of an existing
        /// <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item and status to update.</param>
        /// <returns>Empty view with 200 status code on success.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionItemId)]
        public EmptyResult UpdateRecordActionItemStatus(UpdateRecordActionItemStatusViewModel viewModel)
        {
            var recordActionItem = _recordActionItemService.Get(viewModel.Id);
            _recordActionItemService.UpdateStatus(recordActionItem, viewModel.Status);

            return new EmptyResult();
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordAction"/> entities associated with a
        /// <see cref="ReportAgendaItem"/>.
        /// </summary>
        /// <param name="recordAgendaItemId">Data store ID of the <see cref="ReportAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordAction"/> for the <see cref="ReportAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult RecordActionPanel(int recordAgendaItemId)
        {
            var viewModel = new RecordActionPartialViewModel(_reportAgendaItemService.Get(recordAgendaItemId));
            return PartialView("_RecordActionPanelPartial", viewModel);
        }

        /// <summary>
        /// Processes a request to update the <see cref="RecordAction.Status"/> of an existing
        /// <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the action and status to update.</param>
        /// <returns>Empty view with 200 status code on success.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionId)]
        public EmptyResult UpdateRecordActionStatus(UpdateRecordActionStatusViewModel viewModel)
        {
            var recordAction = _recordActionService.Get(viewModel.Id);
            _recordActionService.UpdateStatus(recordAction, viewModel.Status);

            return new EmptyResult();
        }

        /// <summary>
        /// Swaps the positions of two <see cref="RecordAction"/> entities.
        /// </summary>
        /// <param name="actionAId">Id of the first <see cref="RecordAction"/> to swap.</param>
        /// <param name="actionBId">Id of the second <see cref="RecordAction"/> to swap.</param>
        /// <returns><see cref="RecordActionPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "actionAId", ResolverIdSource.BaseActionId)]
        public PartialViewResult SwapRecordActionPositions(int actionAId, int actionBId)
        {
            var actionA = _recordActionService.Get(actionAId);
            var actionB = _recordActionService.Get(actionBId);

            _recordActionService.SwapPositions(actionA, actionB);

            return RecordActionPanel(actionA.ReportAgendaItem.Id);
        }

        /// <summary>
        /// Gets the modal contents for commenting on a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAction"/> to comment on.</param>
        /// <returns>Modal contents with form to comment on a <see cref="RecordAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult CommentRecordActionModal(int id)
        {
            var viewModel = new CommentRecordActionViewModel(_recordActionService.Get(id));
            return PartialView("_CommentRecordActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the action and comment.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionId)]
        public PartialViewResult CommentRecordActionModal(CommentRecordActionViewModel viewModel)
        {
            var result = default(PartialViewResult);
            var actionToComment = _recordActionService.Get(viewModel.Id);

            try
            {
                actionToComment.Comments = viewModel.Comments;
                _recordActionService.Save(actionToComment);
            }
            catch (ModelInvalidException exception)
            {
                viewModel = new CommentRecordActionViewModel(actionToComment);
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_CommentRecordActionModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAction"/> to update.</param>
        /// <returns>Modal contents with form to update a <see cref="RecordAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult UpdateRecordActionModal(int id)
        {
            var viewModel = new UpdateRecordActionViewModel(_recordActionService.Get(id));
            return PartialView("_UpdateRecordActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.BaseActionId)]
        public PartialViewResult UpdateRecordActionModal(UpdateRecordActionViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingAgendaAction = new UpdateRecordActionDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordActionService.Save(updatingAgendaAction);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordActionModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="recordAgendaItemId">
        /// ID of the <see cref="ReportAgendaItem"/> to raise the <see cref="RecordAction"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordActionModal(int recordAgendaItemId)
        {
            var viewModel = new NewRecordActionViewModel(_reportAgendaItemService.Get(recordAgendaItemId));
            return PartialView("_NewRecordActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "RecordAgendaItemId", ResolverIdSource.ReportAgendaItemId)]
        public PartialViewResult NewRecordActionModal(NewRecordActionViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordAction = new NewRecordActionDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordActionService.Save(newRecordAction);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordActionModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Returns all the section headers for a given meeting.
        /// </summary>
        /// <returns>A JSON object representation of the related section headers.</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "ReportId", ResolverIdSource.ReportId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "SectionHeaderId", ResolverIdSource.ReportSectionHeaderId)]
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
                GetRepository<ReportSectionHeader>().Save(sectionHeader);
                AddMeetingSectionHeaderToNextAgenda(sectionHeader.Id, reportSectionHeaderViewModel.NextAgenda);
                returnable.Id = sectionHeader.Id;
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
        /// Saves the agenda item, also passes back the Id of the newly created Agenda Item
        /// So that the list can be updated to the item that was just added.
        /// </summary>
        /// <param name="reportAgendaItemViewModel"></param>
        /// <returns></returns>
        private JsonResult SaveAgendaItem(ReportAgendaItemViewModel reportAgendaItemViewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var agendaItem = ConvertAgendaItemToDomainModel(reportAgendaItemViewModel);
                GetRepository<ReportAgendaItem>().Save(agendaItem);
                AddMeetingAgendaItemToNextAgenda(agendaItem.Id, reportAgendaItemViewModel.NextAgenda);
                returnable.Id = agendaItem.Id;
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
            var report = GetRepository<Report>()
                .Get((reports) => reports.Id == reportId)
                .FirstOrDefault();

            if (report != null)
            {
                report.ReportSectionHeaders = GetRepository<ReportSectionHeader>()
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
                            IsDeleted = sectionheader.IsDeleted,
                            NextAgenda = sectionheader.AddToNextAgenda
                        });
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
        private List<ReportSectionHeaderViewModel> OrderSectionHeaders(
            IEnumerable<ReportSectionHeaderViewModel> unorderedSectionHeaders)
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
        private ReportSectionHeader ConvertSectionHeaderToDomainModel(
            ReportSectionHeaderViewModel reportSectionHeaderViewModel)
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
        /// <param name="unorderedAgendaItems"></param>
        /// <returns></returns>
        private List<ReportAgendaItemViewModel> OrderAgendaItems(
            IEnumerable<ReportAgendaItemViewModel> unorderedAgendaItems)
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportSectionHeaderId)]
        public JsonResult GetAgendaItems(ReportSectionHeaderViewModel viewModel)
        {
            var agendaItems = default(IEnumerable<ReportAgendaItemViewModel>);

            var sectionHeader = GetRepository<ReportSectionHeader>()
                .Get((reportSectionHeader) => reportSectionHeader.Id == viewModel.Id)
                .FirstOrDefault();

            if (sectionHeader != null)
            {
                var agendaItem = GetRepository<ReportAgendaItem>()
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
        private IEnumerable<ReportAgendaItemViewModel> convertListOfAgendaItemsToViewModel(
            IEnumerable<ReportAgendaItem> listOfAgendaItems)
        {
            var reportAgendaItemViewModel = new List<ReportAgendaItemViewModel>();
            foreach (var agendaItem in listOfAgendaItems)
            {
                var viewModel = new ReportAgendaItemViewModel
                {
                    Id = agendaItem.Id,
                    Name = agendaItem.Name,
                    Position = agendaItem.Position,
                    SectionHeaderId = agendaItem.ReportSectionHeaderId,
                    IsDeleted = agendaItem.IsDeleted,
                    NextAgenda = agendaItem.AddToNextAgenda
                };
                reportAgendaItemViewModel.Add(viewModel);
            }

            return OrderAgendaItems(reportAgendaItemViewModel);
        }

        /// <summary>
        /// Returns References based on the Agenda that is currently selected.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "AgendaId", ResolverIdSource.ReportAgendaItemId)]
        public JsonResult GetExistingReferences(ReportReferencesViewModel viewModel)
        {
            var viewModelRefernces = new List<ReportReferencesViewModel>();
            var references = GetRepository<RecordReference>()
                .Get(r => r.RecordAgendaItem.Id == viewModel.AgendaId);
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
        private List<ReportReferencesViewModel> ConvertReferencesToViewModel(IEnumerable<RecordReference> references)
        {
            var returnable = new List<ReportReferencesViewModel>();
            foreach (var reference in references)
            {
                returnable.Add(
                    new ReportReferencesViewModel
                    {
                        RevisionId = reference.Revision.Id,
                        Order = reference.Position,
                        Group = reference.Revision.Meeting.Group.Name,
                        Type = reference.Revision.Document.Type.Name,
                        RevisionName = reference.Revision.DocumentNumberForRevision,
                        Id = reference.Id,
                        IsDeleted = reference.State == AgendaItemElementState.Closed
                    });
            }

            returnable = returnable.OrderBy(r => r.Order)
                .ToList();
            return returnable;
        }

        /// <summary>
        /// Moves a given Report Reference up by 1 until it reaches 1.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportReferenceId)]
        public JsonResult DecreaseReferencePosition(ReportReferencesViewModel viewModel)
        {
            var minimumOrderValue = 1;
            var decrementValue = 1;
            var returnable = new SaveResultViewModel();
            try
            {
                var reference = GetRepository<RecordReference>()
                    .Get(r => r.Id == viewModel.Id)
                    .FirstOrDefault();
                if (reference.Position <= minimumOrderValue)
                {
                    throw new ArgumentException();
                }

                var existingOrder = reference.Position;
                reference.Position = reference.Position - decrementValue;
                GetRepository<RecordReference>()
                    .Save(reference);
                returnable.Success = true;
            }
            catch (ArgumentException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Moves a given Report Reference down the list by 1.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportReferenceId)]
        public JsonResult IncreaseReferencePosition(ReportReferencesViewModel viewModel)
        {
            var incrementValue = 1;
            var returnable = new SaveResultViewModel();
            try
            {
                var reference = GetRepository<RecordReference>()
                    .Get(r => r.Id == viewModel.Id)
                    .FirstOrDefault();
                var existingOrder = reference.Position;
                reference.Position = reference.Position + incrementValue;
                GetRepository<RecordReference>()
                    .Save(reference);
                returnable.Success = true;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves an updated Agenda Item that has had the <see cref="IsDeleted"/> changed.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportAgendaItemId)]
        public JsonResult StrikeAgendaItem(StrikeThroughViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var agendaItem = MarkAgenaItemAsStrikedThrough(viewModel.Id, viewModel.Setting);
                GetRepository<ReportAgendaItem>().Save(agendaItem);
                returnable.Success = true;
            }
            catch (EntityNotFoundException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the Free Text for a given section of a Record of Meeting.
        /// </summary>
        /// <param name="viewModel">Section Id and Section enum.</param>
        /// <returns>String.Empty if null, otherwise returns the FreeText for that element.</returns>
        [HttpPost]
        public JsonResult GetMeetingComments(FreeTextViewModel viewModel)
        {
            var repository = GetFreeText(viewModel.ReportSectionType, viewModel.Id);
            return Json(repository, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves Free Text for a section on the Record of Meeting. A section could be:
        /// A Section Header, Agenda Item, Reference, Action or Action Item.
        /// </summary>
        /// <param name="viewModel">The Type of Section, the Id of that section and the Free Text.</param>
        /// <returns>Success/fail in JSON format.</returns>
        [HttpPost]
        public JsonResult SaveMeetingComments(FreeTextViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                if (viewModel.FreeText == null)
                {
                    viewModel.FreeText = string.Empty;
                }

                SaveFreeText(viewModel.ReportSectionType, viewModel.Id, viewModel.FreeText);
                returnable.Success = true;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        private string GetFreeText(ReportSectionType reportSectionType, int id)
        {
            if (reportSectionType == ReportSectionType.Report_Action)
            {
                var freetext = GetRepository<RecordAction>()
                    .Get(reportAction => reportAction.Id == id)
                    .Select(ra => ra.Comments).FirstOrDefault();
                if (freetext == null)
                {
                    freetext = string.Empty;
                }

                return freetext;
            }
            else if (reportSectionType == ReportSectionType.Report_Agenda_Item)
            {
                var freetext = GetRepository<ReportAgendaItem>()
                    .Get(reportAgendaItem => reportAgendaItem.Id == id)
                    .Select(rai => rai.FreeText).FirstOrDefault();
                if (freetext == null)
                {
                    freetext = string.Empty;
                }

                return freetext;
            }
            else if (reportSectionType == ReportSectionType.Report_Reference)
            {
                var freetext = GetRepository<RecordReference>()
                    .Get(reportReference => reportReference.Id == id)
                    .Select(rr => rr.Comments).FirstOrDefault();
                if (freetext == null)
                {
                    freetext = string.Empty;
                }

                return freetext;
            }
            else
            {
                var freetext = GetRepository<ReportSectionHeader>()
                    .Get(ReportSectionHeader => ReportSectionHeader.Id == id)
                    .Select(rsh => rsh.FreeText).FirstOrDefault();
                if (freetext == null)
                {
                    freetext = string.Empty;
                }

                return freetext;
            }
        }

        private void SaveFreeText(ReportSectionType reportSectionType, int id, string content)
        {
            if (reportSectionType == ReportSectionType.Report_Action)
            {
                var item = GetRepository<RecordAction>()
                    .Get(reportAction => reportAction.Id == id).FirstOrDefault();
                item.Comments = content;
                GetRepository<RecordAction>().Save(item);
            }
            else if (reportSectionType == ReportSectionType.Report_Agenda_Item)
            {
                var item = GetRepository<ReportAgendaItem>()
                    .Get(reportAgendaItem => reportAgendaItem.Id == id).FirstOrDefault();
                item.FreeText = content;
                GetRepository<ReportAgendaItem>().Save(item);
            }
            else if (reportSectionType == ReportSectionType.Report_Reference)
            {
                var item = GetRepository<RecordReference>()
                    .Get(reportReference => reportReference.Id == id).FirstOrDefault();
                item.Comments = content;
                GetRepository<RecordReference>().Save(item);
            }
            else
            {
                var item = GetRepository<ReportSectionHeader>()
                    .Get(reportSectionHeader => reportSectionHeader.Id == id).FirstOrDefault();
                item.FreeText = content;
                GetRepository<ReportSectionHeader>().Save(item);
            }
        }

        /// <summary>
        /// Fetches the Agenda Item <see cref="id"/> and changes the <see cref="IsDeleted"/> variable to the value of <see cref="setting"/>.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        private ReportAgendaItem MarkAgenaItemAsStrikedThrough(int id, bool setting)
        {
            var agendaItem = GetRepository<ReportAgendaItem>()
                .Get(r => r.Id == id)
                .FirstOrDefault();
            agendaItem.IsDeleted = setting;

            if (setting)
            {
                return MarkActionsAsDeleted(agendaItem);
            }

            return agendaItem;
        }

        /// <summary>
        /// Marks children of Agenda Items as Striked Through.
        /// </summary>
        /// <param name="agendaItem"></param>
        /// <returns></returns>
        private static ReportAgendaItem MarkActionsAsDeleted(ReportAgendaItem agendaItem)
        {
            foreach (var action in agendaItem.ReportActions)
            {
                action.Status = DiscussionStatus.Discussed;
            }

            return agendaItem;
        }

        /// <summary>
        /// Saves a section header with a modified IsDeleted value.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.ReportSectionHeaderId)]
        public JsonResult StrikeSectionHeader(StrikeThroughViewModel viewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var sectionHeader = MarkSectionHeaderAsStrikedThrough(viewModel.Id, viewModel.Setting);
                GetRepository<ReportSectionHeader>().Save(sectionHeader);
                returnable.Success = true;
            }
            catch (EntityNotFoundException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }
            catch (DbUpdateException ex)
            {
                returnable.ExceptionMessage = ex.Message;
            }

            return Json(returnable, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Ensures that when the Section Header is marked for un-deletion, that the
        /// child elements are not changed (may not want to change the child elements and
        /// these can be manually changed anyway).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        private ReportSectionHeader MarkSectionHeaderAsStrikedThrough(int id, bool setting)
        {
            var sectionHeader = GetRepository<ReportSectionHeader>()
                .Get(sh => sh.Id == id)
                .FirstOrDefault();

            sectionHeader.IsDeleted = setting;

            if (setting)
            {
                foreach (var agendaItem in sectionHeader.ReportAgendaItems)
                {
                    agendaItem.IsDeleted = true;
                    MarkActionsAsDeleted(agendaItem);
                }
            }

            return sectionHeader;
        }

        /// <summary>
        /// Given the Id of a Meeting Action Item/Report Section header, set the bit to
        /// ensure that this item is moved over to the next Agenda.
        /// </summary>
        /// <param name="id">The Id of the Section Header to set the bit for.</param>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportSectionHeaderId)]
        public JsonResult AddMeetingSectionHeaderToNextAgenda(int id, bool set)
        {
            var saveResult = new SaveResultViewModel();
            try
            {
                var sectionHeader = GetRepository<ReportSectionHeader>().Get(rsh => rsh.Id == id).FirstOrDefault();
                if (sectionHeader != null)
                {
                    sectionHeader.AddToNextAgenda = set;
                    GetRepository<ReportSectionHeader>().Save(sectionHeader);
                    saveResult.Success = true;
                }
            }
            catch (DbUpdateException ex)
            {
                saveResult.ExceptionMessage = ex.Message;
            }

            return Json(saveResult, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Given the Id of a Meeting Action Item/Report Agenda Item, set the bit to
        /// ensure that this item is moved over to the next Agenda.
        /// </summary>
        /// <param name="id">The Id of the Section Header to set the bit for.</param>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.ReportAgendaItemId)]
        public JsonResult AddMeetingAgendaItemToNextAgenda(int id, bool set)
        {
            var saveResult = new SaveResultViewModel();
            try
            {
                var agendaItem = GetRepository<ReportAgendaItem>().Get(rsh => rsh.Id == id).FirstOrDefault();
                agendaItem.AddToNextAgenda = set;
                GetRepository<ReportAgendaItem>().Save(agendaItem);
                saveResult.Success = true;
            }
            catch (DbUpdateException ex)
            {
                saveResult.ExceptionMessage = ex.Message;
            }

            return Json(saveResult, JsonRequestBehavior.AllowGet);
        }
    }
}
