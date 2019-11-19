using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.UpdateModal;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.PermissionService;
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
        /// Service to use when working with <see cref="RecordService"/> entities.
        /// </summary>
        private readonly RecordService _recordService;

        /// <summary>
        /// Service to use when working with <see cref="RecordSectionHeader"/> entities.
        /// </summary>
        private readonly RecordSectionHeaderService _recordSectionHeaderService;

        /// <summary>
        /// Service to use when working with <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        private readonly RecordAgendaItemService _recordAgendaItemService;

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
        /// Builder for building a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="nationService">Service for interaction with <see cref="Nation"/> entities.</param>
        /// <param name="communityService">Service for interaction with <see cref="Community"/> entities.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public ReportController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            INationService nationService,
            ICommunityService communityService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _recordService = new RecordService(unitOfWork);
            _recordSectionHeaderService = new RecordSectionHeaderService(unitOfWork);
            _recordAgendaItemService = new RecordAgendaItemService(unitOfWork);
            _recordReferenceService = new RecordReferenceService(unitOfWork);
            _recordActionService = new RecordActionService(unitOfWork);
            _recordActionItemService = new RecordActionItemService(unitOfWork);
            _newRecordActionItemDomainModelBuilder = new NewRecordActionItemDomainModelBuilder(UnitOfWork, sharePointWebService, permissionChecker);
            _updateRecordActionItemDomainModelBuilder = new UpdateRecordActionItemDomainModelBuilder(UnitOfWork, sharePointWebService, permissionChecker);
            var releasabilityMembersViewModelBuilder = new ReleasabilityMembersViewModelBuilder(communityService, nationService);
            _releasabilityEditorModelBuilder = new ReleasabilityEditorModelBuilder(releasabilityService, releasabilityMembersViewModelBuilder);
            _classificationEditorModelBuilder = new ClassificationEditorModelBuilder(classificationService);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
        }

        /// <summary>
        /// Gets the Report for editing based on a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="id">Meeting Id.</param>
        /// <returns>View for editing the Report.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ActionResult EditReportForMeeting(int id)
        {
            var report = GetRepository<Record>()
                .Get(r => r.Meeting.Id == id)
                .FirstOrDefault();
            return RedirectToAction("Index", new { id = report.Id });
        }

        /// <summary>
        /// Navigate to /Report to get the default Index result.
        /// </summary>
        /// <returns> Returns the Report's Index.cshtml view.</returns>
        [GroupSideBar("id", ResolverIdSource.RecordId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.RecordId)]
        public ActionResult Index(int id)
        {
            var report = GetRepository<Record>().Get(id);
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
        /// Gets the partial panel used to display <see cref="RecordSectionHeader"/> entities associated with an
        /// <see cref="Record"/>.
        /// </summary>
        /// <param name="recordId">Data store ID of the <see cref="Record"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordSectionHeader"/> for the <see cref="Record"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordId", ResolverIdSource.RecordId)]
        public PartialViewResult RecordSectionHeaderPanel(int recordId)
        {
            var viewModel = new RecordSectionHeaderPartialViewModel(
                _recordService.Get(recordId));
            return PartialView("_RecordSectionHeaderPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="RecordSectionHeader"/> entities.
        /// </summary>
        /// <param name="sectionHeaderAId">Id of the first <see cref="RecordSectionHeader"/> to swap.</param>
        /// <param name="sectionHeaderBId">Id of the second <see cref="RecordSectionHeader"/> to swap.</param>
        /// <returns><see cref="RecordSectionHeaderPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            "sectionHeaderAId",
            ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult SwapRecordSectionHeaderPositions(int sectionHeaderAId, int sectionHeaderBId)
        {
            var sectionHeaderA = _recordSectionHeaderService.Get(sectionHeaderAId);
            var sectionHeaderB = _recordSectionHeaderService.Get(sectionHeaderBId);

            _recordSectionHeaderService.SwapPositions(sectionHeaderA, sectionHeaderB);

            return RecordSectionHeaderPanel(sectionHeaderA.Record.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordSectionHeader"/>.
        /// </summary>
        /// <param name="recordId">ID of the <see cref="Record"/> to raise the <see cref="RecordSectionHeader"/> in.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordSectionHeader"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordId", ResolverIdSource.RecordId)]
        public PartialViewResult NewRecordSectionHeaderModal(int recordId)
        {
            var viewModel = new NewRecordSectionHeaderViewModelBuilder(UnitOfWork)
                .SetRecord(_recordService.Get(recordId))
                .Build();
            return PartialView("_NewRecordSectionHeaderModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordSectionHeader"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(NewRecordSectionHeaderViewModel.RecordId),
            ResolverIdSource.RecordId)]
        public PartialViewResult NewRecordSectionHeaderModal(NewRecordSectionHeaderViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordSectionHeader = new NewRecordSectionHeaderDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordSectionHeaderService.Save(newRecordSectionHeader);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewRecordSectionHeaderViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordSectionHeaderModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="RecordSectionHeader"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordSectionHeader"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="RecordSectionHeader"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult UpdateRecordSectionHeaderModal(int id)
        {
            var viewModel = new UpdateRecordSectionHeaderViewModel(_recordSectionHeaderService.Get(id));
            return PartialView("_UpdateRecordSectionHeaderModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="RecordSectionHeader"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(UpdateRecordSectionHeaderViewModel.Id),
            ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult UpdateRecordSectionHeaderModal(UpdateRecordSectionHeaderViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingRecordSectionHeader = new UpdateRecordSectionHeaderDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordSectionHeaderService.Save(updatingRecordSectionHeader);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordSectionHeaderModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordAgendaItem"/> entities associated with an
        /// <see cref="RecordSectionHeader"/>.
        /// </summary>
        /// <param name="sectionHeaderId">Data store ID of the <see cref="RecordSectionHeader"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordAgendaItem"/> for the <see cref="RecordSectionHeader"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            "sectionHeaderId",
            ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult RecordAgendaItemPanel(int sectionHeaderId)
        {
            var viewModel = new RecordAgendaItemPartialViewModel(
                _recordSectionHeaderService.Get(sectionHeaderId));
            return PartialView("_RecordAgendaItemPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        /// <param name="agendaItemAId">Id of the first <see cref="RecordAgendaItem"/> to swap.</param>
        /// <param name="agendaItemBId">Id of the second <see cref="RecordAgendaItem"/> to swap.</param>
        /// <returns><see cref="RecordAgendaItemPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemAId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult SwapRecordAgendaItemPositions(int agendaItemAId, int agendaItemBId)
        {
            var agendaItemA = _recordAgendaItemService.Get(agendaItemAId);
            var agendaItemB = _recordAgendaItemService.Get(agendaItemBId);

            _recordAgendaItemService.SwapPositions(agendaItemA, agendaItemB);

            return RecordAgendaItemPanel(agendaItemA.RecordSectionHeader.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="recordSectionHeaderId">
        /// ID of the <see cref="RecordSectionHeader"/> to raise the <see cref="RecordAgendaItem"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordAgendaItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordSectionHeaderId", ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult NewRecordAgendaItemModal(int recordSectionHeaderId)
        {
            var viewModel = new NewRecordAgendaItemViewModelBuilder(UnitOfWork)
                .SetRecordSectionHeader(_recordSectionHeaderService.Get(recordSectionHeaderId))
                .Build();
            return PartialView("_NewRecordAgendaItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(NewRecordAgendaItemViewModel.RecordSectionHeaderId),
            ResolverIdSource.RecordSectionHeaderId)]
        public PartialViewResult NewRecordAgendaItemModal(NewRecordAgendaItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordAgendaItem = new NewRecordAgendaItemDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordAgendaItemService.Save(newRecordAgendaItem);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewRecordAgendaItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordAgendaItemModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAgendaItem"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="RecordAgendaItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult UpdateRecordAgendaItemModal(int id)
        {
            var viewModel = new UpdateRecordAgendaItemViewModel(_recordAgendaItemService.Get(id));
            return PartialView("_UpdateRecordAgendaItemModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(UpdateRecordAgendaItemViewModel.Id),
            ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult UpdateRecordAgendaItemModal(UpdateRecordAgendaItemViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingRecordAgendaItem = new UpdateRecordAgendaItemDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _recordAgendaItemService.Save(updatingRecordAgendaItem);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordAgendaItemModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordReference"/> entities associated with a
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="agendaItemId">Data store ID of the <see cref="RecordAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordReference"/> for the <see cref="RecordAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult RecordReferencePanel(int agendaItemId)
        {
            var viewModel = new RecordReferencePartialViewModel(_recordAgendaItemService.Get(agendaItemId));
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "referenceAId", ResolverIdSource.RecordReferenceId)]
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
        /// ID of the <see cref="RecordAgendaItem"/> to raise the <see cref="RecordReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult NewRecordReferenceModal(int recordAgendaItemId)
        {
            var viewModel = new NewRecordReferenceViewModelBuilder(UnitOfWork)
                .SetRecordAgendaItem(_recordAgendaItemService.Get(recordAgendaItemId))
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "RecordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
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
                var errorViewModel = new NewRecordReferenceViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordReferenceModal", errorViewModel);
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, nameof(ReferenceableRevisionQueryModel.ContainingEntityId), ResolverIdSource.RecordAgendaItemId)]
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
        /// Gets a list of <see cref="Revision"/> that can be added as a reference.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be referenced.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, nameof(ReferenceableRevisionAutoCompleteQueryModel.ContainingEntityId), ResolverIdSource.RecordAgendaItemId)]
        public ActionResult GetReferenceableRevisionsAutoCompleteResult(ReferenceableRevisionAutoCompleteQueryModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    result = Json(_recordReferenceService.GetReferenceableRevisionsSearch(group, documentType, model.Query)
                        .Select(
                            revision => new
                            {
                                id = revision.Id,
                                name = revision.Document.Title
                            })
                        .OrderBy(document => document.name));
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
        /// Gets the modal contents for updating a <see cref="RecordReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordReference"/> to update.</param>
        /// <returns>Modal contents with form to update a <see cref="RecordReference"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordReferenceId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.RecordReferenceId)]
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
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="agendaItemId">Data store ID of the <see cref="RecordAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordActionItem"/> for the <see cref="RecordAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult RecordActionItemPanel(int agendaItemId)
        {
            var viewModel = new RecordActionItemPartialViewModel(
                _recordAgendaItemService.Get(agendaItemId));

            return PartialView("_RecordActionItemPanelPartial", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="recordAgendaItemId">
        /// ID of the <see cref="RecordAgendaItem"/> to raise the <see cref="RecordActionItem"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordActionItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult NewRecordActionItemModal(int recordAgendaItemId)
        {
            var viewModel = new NewRecordActionItemViewModelBuilder(UnitOfWork)
                .SetRecordAgendaItem(_recordAgendaItemService.Get(recordAgendaItemId))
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "RecordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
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
                var errorViewModel = new NewRecordActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewRecordActionItemModal", errorViewModel);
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
                var errorViewModel = new UpdateRecordActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateRecordActionItemModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="RecordAction"/> entities associated with a
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        /// <param name="agendaItemId">Data store ID of the <see cref="RecordAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="RecordAction"/> for the <see cref="RecordAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult RecordActionPanel(int agendaItemId)
        {
            var viewModel = new RecordActionPartialViewModel(_recordAgendaItemService.Get(agendaItemId));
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

            return RecordActionPanel(actionA.RecordAgendaItem.Id);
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
            var recordAction = _recordActionService.Get(id);

            var builder = new UpdateRecordActionViewModelBuilder(
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder,
                GetCurrentUser());

            var viewModel = builder
                .WithRecordAction(recordAction)
                .Build();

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
                var updatingAgendaAction = new UpdateRecordActionDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityMembersHelper)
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
        /// ID of the <see cref="RecordAgendaItem"/> to raise the <see cref="RecordAction"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="RecordAction"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "recordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult NewRecordActionModal(int recordAgendaItemId)
        {
            var recordAgenda = _recordAgendaItemService.Get(recordAgendaItemId);

            var builder = new NewRecordActionViewModelBuilder(
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder,
                GetCurrentUser());

            var viewModel = builder
                .WithRecordAgendaItem(recordAgenda)
                .Build();

            return PartialView("_NewRecordActionModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "RecordAgendaItemId", ResolverIdSource.RecordAgendaItemId)]
        public PartialViewResult NewRecordActionModal(NewRecordActionViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newRecordAction = new NewRecordActionDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityMembersHelper)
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.RecordId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsManage, "ReportId", ResolverIdSource.RecordId)]
        public JsonResult SaveReportSectionHeader(RecordSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            return SaveSectionHeader(reportSectionHeaderViewModel);
        }

        /// <summary>
        /// Get the next position for the Section Headers.
        /// </summary>
        /// <returns>JSON format containing the <see cref="Position"/> property.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public JsonResult GetNextSectionHeaderPosition(int id)
        {
            var model = GetRepository<RecordSectionHeader>().Get(s => s.Record.Meeting.Id == id);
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
        /// Given the Id of a Meeting Action Item/Report Section header, set the bit to
        /// ensure that this item is moved over to the next Agenda.
        /// </summary>
        /// <param name="id">The Id of the Section Header to set the bit for.</param>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.RecordSectionHeaderId)]
        public JsonResult AddMeetingSectionHeaderToNextAgenda(int id, bool set)
        {
            var saveResult = new SaveResultViewModel();
            try
            {
                var sectionHeader = GetRepository<RecordSectionHeader>().Get(rsh => rsh.Id == id).FirstOrDefault();
                if (sectionHeader != null)
                {
                    sectionHeader.State = set ? AgendaItemElementState.Open : AgendaItemElementState.Closed;
                    GetRepository<RecordSectionHeader>().Save(sectionHeader);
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
        /// Method responsible for actually saving the section header. Performs validation on the view model
        /// to ensure that the data is valid.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel">The data from the view model.</param>
        /// <returns>JSON result returns whether the process was successful or not.</returns>
        private JsonResult SaveSectionHeader(RecordSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            var returnable = new SaveResultViewModel();
            try
            {
                var sectionHeader = ConvertSectionHeaderToDomainModel(reportSectionHeaderViewModel);
                GetRepository<RecordSectionHeader>().Save(sectionHeader);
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
        /// Based on a Report Id, return that given Report from the Database with the associated
        /// Report Section Headers. The Report Section Headers can be accessed using the
        /// <see cref="GetReportSectionHeaders()"/> on the Report.
        /// </summary>
        /// <param name="reportId">The known Id of the report you want to return from the Database.</param>
        /// <returns>A single report with the Report Section Headers populated.</returns>
        private Record GetReportWithSectionHeaders(int reportId)
        {
            var report = GetRepository<Record>()
                .Get((reports) => reports.Id == reportId)
                .FirstOrDefault();

            if (report != null)
            {
                report.RecordSectionHeaders = GetRepository<RecordSectionHeader>()
                    .Get(sh => sh.Record.Id == report.Id)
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
        private IEnumerable<RecordSectionHeaderViewModel> ConvertReportSectionHeadersToViewModel(Record report)
        {
            var reportSectionHeaderViewModel = new List<RecordSectionHeaderViewModel>();
            if (report != null)
            {
                var sectionHeaders = report.RecordSectionHeaders;
                foreach (var sectionheader in sectionHeaders)
                {
                    reportSectionHeaderViewModel.Add(
                        new RecordSectionHeaderViewModel
                        {
                            Id = sectionheader.Id,
                            Name = sectionheader.Name,
                            Position = sectionheader.Position,
                            AllDiscussed = sectionheader.AllDiscussed,
                            NextAgenda = sectionheader.State == AgendaItemElementState.Open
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
        private List<RecordSectionHeaderViewModel> OrderSectionHeaders(
            IEnumerable<RecordSectionHeaderViewModel> unorderedSectionHeaders)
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
        private RecordSectionHeader ConvertSectionHeaderToDomainModel(
            RecordSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            var record = GetRepository<Record>().Get(reportSectionHeaderViewModel.ReportId);

            var sectionHeader = new RecordSectionHeader(reportSectionHeaderViewModel.Id)
            {
                Name = reportSectionHeaderViewModel.Name,
                Position = reportSectionHeaderViewModel.Position,
                Record = record
            };
            return sectionHeader;
        }
    }
}
