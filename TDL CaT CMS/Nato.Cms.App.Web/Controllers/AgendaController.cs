using System;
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
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.DeleteModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.UpdateModal;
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
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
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
        /// Service to use when working with <see cref="AgendaService"/> entities.
        /// </summary>
        private readonly AgendaService _agendaService;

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
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        ///  Builder for building the editor template for <see cref="Releasability"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for building individual members of the <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityMembersViewModelBuilder _releasabilityMembersViewModelBuilder;

        /// <summary>
        /// Members helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Service for interaction with <see cref="Nation"/> entities.
        /// </summary>
        private readonly INationService _nationService;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Service for interaction with <see cref="Community"/> entities.
        /// </summary>
        private readonly ICommunityService _communityService;

        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> entities.</param>
        /// <param name="releasabilityMembersHelper">Helper for determining the <see cref="Releasability"/> from the view model.</param>
        public AgendaController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            IClassificationService classificationService,
            IMeetingService meetingService)
            : base(logger, unitOfWork)
        {
            _agendaService = new AgendaService(unitOfWork);
            _agendaSectionHeaderService = new AgendaSectionHeaderService(unitOfWork);
            _agendaAgendaItemService = new AgendaAgendaItemService(unitOfWork);
            _agendaReferenceService = new AgendaReferenceService(unitOfWork);
            _agendaActionService = new AgendaActionService(unitOfWork);
            _agendaActionItemService = new AgendaActionItemService(unitOfWork);
            _releasabilityService = new ReleasabilityService(unitOfWork);
            _nationService = new NationService(unitOfWork, sharePointWebService, _releasabilityService);
            _communityService = new CommunityService(unitOfWork, _releasabilityService);
            _releasabilityMembersViewModelBuilder = new ReleasabilityMembersViewModelBuilder(_communityService, _nationService);
            _releasabilityEditorModelBuilder = new ReleasabilityEditorModelBuilder(_releasabilityService, _releasabilityMembersViewModelBuilder);
            _updateAgendaActionItemDomainModelBuilder = new UpdateAgendaActionItemDomainModelBuilder(unitOfWork, sharePointWebService);
            _classificationEditorModelBuilder = new ClassificationEditorModelBuilder(classificationService);
            _meetingService = meetingService;
            _classificationService = classificationService;
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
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
                var newAgenda = new Agenda { Meeting = meeting };
                GetRepository<Agenda>().Save(newAgenda);
            }

            // Populate view model to return.
            var viewModel = new AgendaViewModel
            {
                AgendaId = meeting.Agenda.Id,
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
        /// Gets the partial panel used to display <see cref="AgendaSectionHeader"/> entities associated with an
        /// <see cref="Agenda"/>.
        /// </summary>
        /// <param name="agendaId">Data store ID of the <see cref="Agenda"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaSectionHeader"/> for the <see cref="Agenda"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaId", ResolverIdSource.AgendaId)]
        public PartialViewResult AgendaSectionHeaderPanel(int agendaId)
        {
            var viewModel = new AgendaSectionHeaderPartialViewModel(
                _agendaService.Get(agendaId));
            return PartialView("_AgendaSectionHeaderPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="AgendaSectionHeader"/> entities.
        /// </summary>
        /// <param name="sectionHeaderAId">Id of the first <see cref="AgendaSectionHeader"/> to swap.</param>
        /// <param name="sectionHeaderBId">Id of the second <see cref="AgendaSectionHeader"/> to swap.</param>
        /// <returns><see cref="AgendaSectionHeaderPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            "sectionHeaderAId",
            ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult SwapAgendaSectionHeaderPositions(int sectionHeaderAId, int sectionHeaderBId)
        {
            var sectionHeaderA = _agendaSectionHeaderService.Get(sectionHeaderAId);
            var sectionHeaderB = _agendaSectionHeaderService.Get(sectionHeaderBId);

            _agendaSectionHeaderService.SwapPositions(sectionHeaderA, sectionHeaderB);

            return AgendaSectionHeaderPanel(sectionHeaderA.Agenda.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="agendaId">ID of the <see cref="Agenda"/> to raise the <see cref="AgendaSectionHeader"/> in.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="AgendaSectionHeader"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaId", ResolverIdSource.AgendaId)]
        public PartialViewResult NewAgendaSectionHeaderModal(int agendaId)
        {
            var viewModel = new NewAgendaSectionHeaderViewModelBuilder(UnitOfWork)
                .SetAgenda(_agendaService.Get(agendaId))
                .Build();
            return PartialView("_NewAgendaSectionHeaderModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(NewAgendaSectionHeaderViewModel.AgendaId),
            ResolverIdSource.AgendaId)]
        public PartialViewResult NewAgendaSectionHeaderModal(NewAgendaSectionHeaderViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var newAgendaSectionHeader = new NewAgendaSectionHeaderDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaSectionHeaderService.Save(newAgendaSectionHeader);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewAgendaSectionHeaderViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaSectionHeaderModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for updating an <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaSectionHeader"/> to update.</param>
        /// <returns>Modal contents with form to update an <see cref="AgendaSectionHeader"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult UpdateAgendaSectionHeaderModal(int id)
        {
            var viewModel = new UpdateAgendaSectionHeaderViewModel(_agendaSectionHeaderService.Get(id));
            return PartialView("_UpdateAgendaSectionHeaderModal", viewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to update.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(UpdateAgendaSectionHeaderViewModel.Id),
            ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult UpdateAgendaSectionHeaderModal(UpdateAgendaSectionHeaderViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                var updatingAgendaSectionHeader = new UpdateAgendaSectionHeaderDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _agendaSectionHeaderService.Save(updatingAgendaSectionHeader);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateAgendaSectionHeaderModal", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="AgendaSectionHeader"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="AgendaSectionHeader"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult DeleteAgendaSectionHeaderModal(int id)
        {
            var viewModel = new DeleteAgendaSectionHeaderViewModel(_agendaSectionHeaderService.Get(id));
            return PartialView("_DeleteAgendaSectionHeaderModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="viewModel">Details of the header to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            nameof(DeleteAgendaSectionHeaderViewModel.Id),
            ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult DeleteAgendaSectionHeaderModal(DeleteAgendaSectionHeaderViewModel viewModel)
        {
            _agendaSectionHeaderService.Delete(_agendaSectionHeaderService.Get(viewModel.Id));
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="AgendaAgendaItem"/> entities associated with an
        /// <see cref="AgendaSectionHeader"/>.
        /// </summary>
        /// <param name="sectionHeaderId">Data store ID of the <see cref="AgendaSectionHeader"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaAgendaItem"/> for the <see cref="AgendaSectionHeader"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.MeetingsManage,
            "sectionHeaderId",
            ResolverIdSource.AgendaSectionHeaderId)]
        public PartialViewResult AgendaAgendaItemPanel(int sectionHeaderId)
        {
            var viewModel = new AgendaAgendaItemPartialViewModel(
                _agendaSectionHeaderService.Get(sectionHeaderId));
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
                var errorViewModel = new NewAgendaAgendaItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaAgendaItemModal", errorViewModel);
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
        /// <param name="agendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaReference"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaReferencePanel(int agendaItemId)
        {
            var viewModel = new AgendaReferencePartialViewModel(_agendaAgendaItemService.Get(agendaItemId));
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
                var errorViewModel = new NewAgendaReferenceViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAgendaReferenceModal", errorViewModel);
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
        /// <param name="agendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaActionItem"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaActionItemPanel(int agendaItemId)
        {
            var viewModel = new AgendaActionItemPartialViewModel(_agendaAgendaItemService.Get(agendaItemId));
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
                var errorViewModel = new UpdateAgendaActionItemViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ModelState.AddModelErrors(exception.ModelErrors);

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_UpdateAgendaActionItemModal", errorViewModel);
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
        /// <param name="agendaItemId">Data store ID of the <see cref="AgendaAgendaItem"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="AgendaAction"/> for the <see cref="AgendaAgendaItem"/>.
        /// </returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "agendaItemId", ResolverIdSource.AgendaAgendaItemId)]
        public PartialViewResult AgendaActionPanel(int agendaItemId)
        {
            var viewModel = new AgendaActionPartialViewModel(_agendaAgendaItemService.Get(agendaItemId));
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
            var agendaItem = _agendaAgendaItemService.Get(agendaItemId);
            var meeting = _meetingService.Get(agendaItem.AgendaSectionHeader.Agenda.Meeting.Id);

            var viewModel = new NewAgendaActionViewModel(agendaItem);

            viewModel.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(meeting.Releasability)
                .Build();

            viewModel.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(meeting.Classification.Id)
                .Build();

            viewModel.UseMeetingsSecurityClassification = true;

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
                var newAgendaAction = new NewAgendaActionDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityMembersHelper)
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
            var agendaAction = _agendaActionService.Get(id);
            var meeting = _meetingService.Get(agendaAction.Meeting.Id);

            // Inherit the Meeting's Classification if not set.
            var classification = agendaAction.Classification
                ?? meeting.Classification;

            // Inherit the Meeting's Releasability if not set.
            var releasability = agendaAction.Releasability
                ?? meeting.Releasability;

            var viewModel = new UpdateAgendaActionViewModel(agendaAction);

            viewModel.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(releasability)
                .Build();

            viewModel.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(classification.Id)
                .Build();

            if (agendaAction.Classification == null
                && agendaAction.Releasability == null)
            {
                viewModel.UseMeetingsSecurityClassification = true;
            }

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
                var updatingAgendaAction = new UpdateAgendaActionDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityMembersHelper, _agendaAgendaItemService)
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
                            CarriedOverFrom = agendaReference,
                            MeetingRaisedAt = agendaReference.MeetingRaisedAt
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
                            CarriedOverFrom = agendaAction,
                            MeetingRaisedAt = agendaAction.MeetingRaisedAt,
                            InheritMeetingsSecurity = agendaAction.InheritMeetingsSecurity,
                            Classification = agendaAction.Classification,
                            Releasability = agendaAction.Releasability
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
                IncludeAllActionees = agendaActionItem.IncludeAllActionees,
                MeetingRaisedAt = agendaActionItem.MeetingRaisedAt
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
