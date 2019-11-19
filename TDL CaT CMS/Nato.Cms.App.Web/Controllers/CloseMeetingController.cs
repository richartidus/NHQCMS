using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.CloseMeeting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.MeetingServices;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class CloseMeetingController : CmsController
    {
        /// <summary>
        /// Service to use when migrating drafts between <see cref="Meeting"/>s.
        /// </summary>
        private readonly DraftMigrationService _draftMigrationService;

        /// <summary>
        /// Service to use when working with <see cref="RecordActionItem"/> entities.
        /// </summary>
        private readonly RecordActionItemService _recordActionItemService;

        /// <summary>
        /// Builder for exisiting <see cref="RecordActionItem"/>s.
        /// </summary>
        private readonly UpdateRecordActionItemDomainModelBuilder _updateRecordActionItemDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="CloseMeetingController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="draftMigrationService">Service for migrating draft documents from one meeting to another.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public CloseMeetingController(
            ILogger logger,
            UnitOfWork unitOfWork,
            DraftMigrationService draftMigrationService,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _draftMigrationService = draftMigrationService;
            _recordActionItemService = new RecordActionItemService(unitOfWork);
            _updateRecordActionItemDomainModelBuilder = new UpdateRecordActionItemDomainModelBuilder(UnitOfWork, sharePointWebService, permissionChecker);
        }

        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ActionResult Close(int id)
        {
            var returnable = default(ActionResult);
            var meeting = GetRepository<Meeting>().Get(id);
            if (!AreAllMeetingActionsDiscussed(id) || !HasANewMeetingBeenOpened(id) || GetActionItemsWithDeadlinesBeforeMeetingClosedDate(meeting).Any())
            {
                returnable = RedirectToAction("CloseMeeting", new { id = id });
            }
            else
            {
                var viewModel = new CloseMeetingViewModel
                {
                    Meeting = meeting,
                    EndDate = DateTime.Today.ToShortDateString(),
                    VotingPeriod = GetRepository<VotingPeriod>().Get().FirstOrDefault(vp => vp.Meeting.Id == id)
                };
                returnable = View(viewModel);
            }

            return returnable;
        }

        /// <summary>
        /// The post back from the meeting closure.
        /// </summary>
        /// <param name="viewModel">Containing the meeting id and the close date for the meetings voting period.</param>
        /// <returns>The same view if the model state is not valid. Success view is it is.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("MeetingId", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", ResolverIdSource.MeetingId)]
        public ActionResult Close(CloseMeetingViewModel viewModel)
        {
            var result = default(ActionResult);

            var oldMeeting = GetRepository<Meeting>().Get(viewModel.MeetingId);

            if (GetListOfChangeProposalsWithNoMovements(oldMeeting).Any() ||
                GetActionItemsWithDeadlinesBeforeMeetingClosedDate(oldMeeting).Any())
            {
                var model = RebuildViewModel(viewModel);
                result = View("CloseMeeting", model);
            }
            else
            {
                viewModel.Meeting = oldMeeting;
                viewModel.VotingPeriodStartDate = oldMeeting.End.Date.AddDays(1);
                ValidateCloseMeetingViewModel(viewModel);

                var errorMessage =
                    "The system was unable to close the Meeting. If problems persist contact system support. Error reference: ";

                if (ModelState.IsValid)
                {
                    using (var transaction = GetRepository<Meeting>().BeginTransaction())
                    {
                        try
                        {
                            CreateNewMeetingAgenda(oldMeeting.Id);
                            var newMeeting = GetGroupsNextMeeting(oldMeeting.Id);

                            viewModel.NewMeetingNumber = newMeeting.Number;
                            viewModel.NewMeetingId = newMeeting.Id;
                            oldMeeting.Close();
                            GetRepository<Meeting>().Save(oldMeeting);
                            newMeeting.Status = MeetingStatus.Open;
                            GetRepository<Meeting>().Save(newMeeting);

                            var votingPeriodViewModel = new VotingPeriodViewModel(newMeeting);
                            votingPeriodViewModel.VotingPeriodEndDate = viewModel.VotingPeriodEndDate;
                            votingPeriodViewModel.VotingPeriodStartDate = viewModel.VotingPeriodStartDate;
                            votingPeriodViewModel.VotingAssociationEndDate = viewModel.VotingAssociationEndDate;
                            viewModel.VotingPeriod = CreateVotingPeriodForNextMeeting(votingPeriodViewModel);

                            // Migrate draft documents to new meeting.
                            _draftMigrationService.MigrateDrafts(oldMeeting, newMeeting, GetCurrentUser());

                            result = View("Success", viewModel);
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            var logId = Logger.LogUnhandledException(ex);
                            ModelState.AddModelError(string.Empty, ex.Message + " " + errorMessage + logId);
                            var errorViewModel = RebuildViewModel(viewModel);
                            viewModel.Errors.Add(logId.ToString());
                            result = View("CloseMeeting", errorViewModel);
                        }
                    }
                }
                else
                {
                    var errorViewModel = RebuildViewModel(viewModel);
                    result = View("CloseMeeting", errorViewModel);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the next meeting by selecting the top date from a list of groups meetings.
        /// Handles the idea of there being many pending meeting for a group.
        /// </summary>
        /// <param name="meetingId">The previous meeting for a group.</param>
        /// <returns>The latest meeting for a group.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "meetingId", ResolverIdSource.MeetingId)]
        public Meeting GetGroupsNextMeeting(int meetingId)
        {
            var returnValue = default(Meeting);
            GetRepository<Meeting>().Get(m => m.Id == meetingId)
                .ToList()
                .ForEach(
                    m =>
                    {
                        returnValue = GetRepository<Meeting>().Get(meeting => meeting.Group.Id == m.Group.Id)
                            .Where(meeting => meeting.Status == MeetingStatus.Planned)
                            .OrderBy(meeting => meeting.Start)
                            .FirstOrDefault();
                    });

            return returnValue;
        }

        /// <summary>
        /// Given a Meeting Id, close a meeting.
        /// - Check that all Meeting Actions are closed.
        /// - Check that all active Change Proposals have a Movement Record.
        /// - The Next Meeting has been entered.
        /// - Do not allow a meeting to be closed if any action item have deadlines before the closed date (including).
        /// </summary>
        /// <param name="id">The meeting to be closed.</param>
        /// <returns>Model containing validation information.</returns>
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        public ActionResult CloseMeeting(int id)
        {
            var viewModel = new CloseMeetingViewModel();
            var meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == id);

            viewModel.Meeting = meeting;
            viewModel.MeetingId = meeting.Id;
            viewModel.ANewMeetingHasBeenOpened = HasANewMeetingBeenOpened(id);
            viewModel.VotingPeriodStartDate = meeting.End.Date.AddDays(1);
            viewModel.ChangeProposalsWithNoMovementsThisMeeting = GetListOfChangeProposalsWithNoMovements(meeting);
            viewModel.ActionItemsWithDeadlinesBeforeMeetingClosedDate = GetActionItemsWithDeadlinesBeforeMeetingClosedDate(meeting);
            viewModel.ActionsNotDiscussed = GetActionsNotDiscussed(meeting);
            viewModel.AllReportActionsClosed = AreAllMeetingActionsDiscussed(id);

            if (viewModel.ANewMeetingHasBeenOpened)
            {
                var nextMeeting = GetGroupsNextMeeting(meeting.Id);

                var votingDateHelper = new MeetingDatesHelper(nextMeeting);
                var meetingDates = votingDateHelper.GetDefaultDates();
                viewModel.VotingPeriodEndDate = meetingDates.VotingPeriodEndDate;
                viewModel.VotingAssociationEndDate = meetingDates.VotingAssociationEndDate;

                // Populate list of drafts that will be migrated when the meeting is closed.
                viewModel.DocumentNumberChanges = GetDocumentNumberChangeViewModel(meeting);
            }

            return View(viewModel);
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
        /// Gets the actions that have not been marked as discussed in a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> id to check.</param>
        /// <returns>A list of actions that have yet to be discussed.</returns>
        private IEnumerable<RecordActionPartialItemViewModel> GetActionsNotDiscussed(Meeting meeting)
        {
            var returnVal = GetRepository<RecordAction>()
                .UnderlyingDbSet()
                .Where(a => a.Status != DiscussionStatus.Discussed)
                .ToList()
                .Where(a => a.Meeting.Id == meeting.Id)
                .Select(recordAction => new RecordActionPartialItemViewModel(recordAction));
            return returnVal;
        }

        /// <summary>
        /// Get Action Items that have deadlines before the <see cref="Meeting"/> close date.
        /// </summary>
        /// <param name="meeting">The close date contained within the meeting details.</param>
        /// <returns>Action Items preventing the <see cref="Meeting"/> from closing.</returns>
        private IEnumerable<RecordActionItemPartialItemViewModel> GetActionItemsWithDeadlinesBeforeMeetingClosedDate(Meeting meeting)
        {
            var actionItems = GetRepository<RecordActionItem>()
                .UnderlyingDbSet()
                .Where(recordActionItem =>
                    recordActionItem.RecordAgendaItem.RecordSectionHeader.Record.Meeting.Id == meeting.Id &&
                    recordActionItem.Deadline <= meeting.End &&
                    recordActionItem.State == AgendaItemElementState.Open)
                .ToList()
                .Select(recordActionItem =>
                    new RecordActionItemPartialItemViewModel(recordActionItem));

            return actionItems;
        }

        /// <summary>
        /// Validate the Close Meeting view model. If errors have occurred, add them to the model state.
        /// </summary>
        /// <param name="viewModel">View model to validate.</param>
        private void ValidateCloseMeetingViewModel(CloseMeetingViewModel viewModel)
        {
            try
            {
                var nextMeeting = GetGroupsNextMeeting(viewModel.Meeting.Id);
                var meetingDatesHelper = new MeetingDatesHelper(nextMeeting);
                meetingDatesHelper.Check(viewModel);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
            }
        }

        /// <summary>
        /// Reconstruct a view model with the properties required by the view.
        /// </summary>
        /// <param name="viewModelToRebuild">View model to rebuild.</param>
        /// <returns>Rebuilt view model, containing the properties required by the view.</returns>
        private CloseMeetingViewModel RebuildViewModel(CloseMeetingViewModel viewModelToRebuild)
        {
            var meeting = GetRepository<Meeting>().Get(viewModelToRebuild.MeetingId);
            return new CloseMeetingViewModel
            {
                Meeting = meeting,
                EndDate = DateTime.Today.ToShortDateString(),
                VotingPeriod = GetRepository<VotingPeriod>().UnderlyingDbSet().FirstOrDefault(vp => vp.Meeting.Id == meeting.Id),
                ChangeProposalsWithNoMovementsThisMeeting = GetListOfChangeProposalsWithNoMovements(meeting),
                AllReportActionsClosed = AreAllMeetingActionsDiscussed(meeting.Id),
                ANewMeetingHasBeenOpened = HasANewMeetingBeenOpened(meeting.Id),
                VotingPeriodStartDate = viewModelToRebuild.VotingPeriodStartDate,
                ActionItemsWithDeadlinesBeforeMeetingClosedDate = GetActionItemsWithDeadlinesBeforeMeetingClosedDate(meeting),
                DocumentNumberChanges = GetDocumentNumberChangeViewModel(meeting)
            };
        }

        /// <summary>
        /// Get the document number change view model.
        /// </summary>
        /// <param name="meeting">The meeting to get the document number for.</param>
        /// <returns>A collection of <see cref="DocumentNumberChangeViewModel"/> view-models.</returns>
        private IEnumerable<DocumentNumberChangeViewModel> GetDocumentNumberChangeViewModel(Meeting meeting)
        {
            var viewModelBuilder = new DocumentNumberChangeViewModelBuilder(UnitOfWork)
                .SetMeeting(GetGroupsNextMeeting(meeting.Id));

            var returnValue = GetRepository<Revision>()
                .UnderlyingDbSet()
                .Where(revision =>
                    revision.Meeting != null
                    && revision.Meeting.Id == meeting.Id)
                .ToList()
                .Where(revision => revision.Status.IsDraft())
                .Select(revision => viewModelBuilder.SetRevisionChanging(revision).Build());

            return returnValue;
        }

        /// <summary>
        /// Gets the new <see cref="Meeting"/> and creates an <see cref="Agenda"/> based on the previous <see cref="Meeting"/>.
        /// </summary>
        /// <param name="previousMeetingId">The previous <see cref="Meeting"/> identifier.</param>
        private void CreateNewMeetingAgenda(int previousMeetingId)
        {
            var nextMeeting = GetGroupsNextMeeting(previousMeetingId);
            var recordOfMeeting = GetRepository<Meeting>().Get(previousMeetingId).RecordOfMeeting;

            CreateAgenda(nextMeeting, recordOfMeeting);
        }

        /// <summary>
        /// Creates the new <see cref="Agenda"/> for the <see cref="Meeting"/>.
        /// Only those items that are stated as either "not deleted" or "carry over" are carried over to the new <see cref="Agenda"/>.
        /// </summary>
        /// <param name="nextMeeting">The new <see cref="Meeting"/> for the <<see cref="Group"/>.</param>
        /// <param name="recordOfMeeting">The <see cref="Record"/> from the last <see cref="Meeting"/>.</param>
        private void CreateAgenda(Meeting nextMeeting, Record recordOfMeeting)
        {
            // Create agenda for the next meeting.
            var agenda = new Agenda { Meeting = nextMeeting };
            GetRepository<Agenda>().Save(agenda);

            // For each record section header that is still open...
            foreach (var recordSectionHeader in recordOfMeeting.RecordSectionHeaders
                .Where(recordSectionHeader => recordSectionHeader.State == AgendaItemElementState.Open))
            {
                // Create the agenda section header (that carries out the record section header).
                var agendaSectionHeader = new AgendaSectionHeader
                {
                    Agenda = agenda,
                    Name = recordSectionHeader.Name,
                    Position = recordSectionHeader.Position
                };
                GetRepository<AgendaSectionHeader>().Save(agendaSectionHeader);

                // For each record agenda item that is still open...
                foreach (var recordAgendaItem in recordSectionHeader.RecordAgendaItems
                    .Where(recordAgendaItem => recordAgendaItem.State == AgendaItemElementState.Open))
                {
                    // Create the agenda agenda item (that carries out the record agenda item).
                    var agendaAgendaItem = new AgendaAgendaItem
                    {
                        AgendaSectionHeader = agendaSectionHeader,
                        Name = recordAgendaItem.Name,
                        Position = recordAgendaItem.Position
                    };
                    GetRepository<AgendaAgendaItem>().Save(agendaAgendaItem);

                    // For each record reference that is still open...
                    var nextPosition = AgendaAgendaItem.StartingActionReferencePosition;
                    foreach (var recordReference in recordAgendaItem.RecordReferences
                        .Where(recordReference => recordReference.State == AgendaItemElementState.Open)
                        .OrderBy(recordReference => recordReference.Position))
                    {
                        // Create the agenda reference (that carries out the record reference).
                        var agendaReference = new AgendaReference
                        {
                            AgendaAgendaItem = agendaAgendaItem,
                            Position = nextPosition++,
                            Revision = recordReference.Revision,
                            CarriedOverFrom = recordReference,
                            MeetingRaisedAt = recordReference.MeetingRaisedAt
                        };
                        GetRepository<AgendaReference>().Save(agendaReference);
                    }

                    // For each record action that is still open...
                    nextPosition = AgendaAgendaItem.StartingActionReferencePosition;
                    foreach (var recordAction in recordAgendaItem.RecordActions
                        .Where(recordAction => recordAction.State == AgendaItemElementState.Open)
                        .OrderBy(recordAction => recordAction.Position))
                    {
                        // Only carry over if the action has no action item relationship, or if the action item is still open
                        if (recordAction.RecordActionItem == null || recordAction.RecordActionItem.State == AgendaItemElementState.Open)
                        {
                            // Create the agenda action (that carries out the record action).
                            var agendaAction = new AgendaAction
                            {
                                AgendaAgendaItem = agendaAgendaItem,
                                Position = nextPosition++,
                                Description = recordAction.Description,
                                CarriedOverFrom = recordAction,
                                MeetingRaisedAt = recordAction.MeetingRaisedAt,
                                InheritMeetingsSecurity = recordAction.InheritMeetingsSecurity,
                                Classification = recordAction.Classification,
                                Releasability = recordAction.Releasability
                            };
                            GetRepository<AgendaAction>().Save(agendaAction);

                            // If action exists as it was raised by a previous action item, create the action item as well.
                            if (recordAction.RecordActionItem != null)
                            {
                                CreateAgendaActionItem(agendaAgendaItem, agendaAction, recordAction.RecordActionItem);
                            }
                        }
                    }

                    // For each new record action item that is still open...
                    foreach (var recordActionItem in recordAgendaItem.RecordActionItems.Where(
                        recordActionItem => recordActionItem.State == AgendaItemElementState.Open))
                    {
                        // Is this a new record action item?
                        if (recordActionItem.IsInitialRaising)
                        {
                            // Create new agenda action to associate new action item with.
                            var agendaAction = new AgendaAction
                            {
                                AgendaAgendaItem = agendaAgendaItem,
                                Position = nextPosition++,
                                Description = $"Note the status of {nextMeeting.Group.Name} Action Item {recordActionItem.FormattedNumber}",
                                MeetingRaisedAt = agendaAgendaItem.AgendaSectionHeader.Agenda.Meeting,
                                InheritMeetingsSecurity = recordActionItem.RecordAction.InheritMeetingsSecurity,
                                Classification = recordActionItem.RecordAction.Classification,
                                Releasability = recordActionItem.RecordAction.Releasability
                            };
                            GetRepository<AgendaAction>().Save(agendaAction);

                            // Create the agenda action item and associate to the agenda action.
                            CreateAgendaActionItem(agendaAgendaItem, agendaAction, recordActionItem);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Creates a <see cref="AgendaActionItem"/> for the <see cref="AgendaAction"/>.
        /// </summary>
        /// <param name="agendaAgendaItem">The <see cref="AgendaAgendaItem"/> to associate the item to.</param>
        /// <param name="agendaAction">The <see cref="AgendaAction"/> to associate the item to.</param>
        /// <param name="recordActionItem">The <see cref="RecordActionItem"/> to use.</param>
        private void CreateAgendaActionItem(AgendaAgendaItem agendaAgendaItem, AgendaAction agendaAction, RecordActionItem recordActionItem)
        {
            // Create the base item and set properties.
            var agendaActionItem = new AgendaActionItem
            {
                AgendaAgendaItem = agendaAgendaItem,
                AgendaAction = agendaAction,
                CarriedOverFrom = recordActionItem,
                Number = recordActionItem.Number,
                Description = recordActionItem.Description,
                Deadline = recordActionItem.Deadline,
                SilenceProcedure = recordActionItem.SilenceProcedure,
                IncludeAllActionees = recordActionItem.IncludeAllActionees,
                MeetingRaisedAt = recordActionItem.MeetingRaisedAt
            };

            // Copy any explicitly included actionees if include all is false.
            if (recordActionItem.IncludeAllActionees == false)
            {
                foreach (var explicitlyIncludedActionee in recordActionItem.ExplicitlyIncludedActionees)
                {
                    agendaActionItem.ExplictlyIncludeActionee(explicitlyIncludedActionee);
                }
            }

            // Copy self exempt actionees.
            foreach (var selfExemptActionee in recordActionItem.SelfExemptedActionees)
            {
                agendaActionItem.SelfExemptActionee(selfExemptActionee);
            }

            // Save the action item.
            GetRepository<AgendaActionItem>().Save(agendaActionItem);

            // Set the action to state that this action item raised it, then save it.
            agendaAction.AgendaActionItem = agendaActionItem;
            GetRepository<AgendaAction>().Save(agendaAction);
        }

        /// <summary>
        /// Get all the change proposals for the meeting.
        /// For each change proposal, check that it has a movement record.
        /// If no movement record is found, throw an exception.
        /// when this is caught, return false,
        /// otherwise, return true.
        /// </summary>
        /// <param name="meeting">The meeting to check for.</param>
        /// <returns>True if all change proposals for a meeting have a movement record, otherwise false.</returns>
        private IEnumerable<ChangeProposal> GetListOfChangeProposalsWithNoMovements(Meeting meeting)
        {
            var changeProposalsWithNoMovementsThisMeeting = new List<ChangeProposal>();

            // Get the voting period for the meeting
            var votingPeriodForTheMeeting = GetRepository<VotingPeriod>()
                .Get(vp => vp.Meeting.Id == meeting.Id)
                .FirstOrDefault();

            // Get all vote-able change proposals for a meeting
            var votableChangeProposalsForAMeeting = GetVoteableChangeProposals(votingPeriodForTheMeeting);

            // Check all change proposals for a movement record.
            foreach (var changeProposal in votableChangeProposalsForAMeeting)
            {
                var movementsThisMeeting = changeProposal.Movements
                    .Where(m => m.Meeting.Id == meeting.Id);
                if (movementsThisMeeting.Count() == 0)
                {
                    changeProposalsWithNoMovementsThisMeeting.Add(changeProposal);
                }
            }

            return changeProposalsWithNoMovementsThisMeeting;
        }

        /// <summary>
        /// Determined whether a voting period exists for the current meeting.
        /// </summary>
        /// <returns>true if exists, else false</returns>
        private VotingPeriod CreateVotingPeriodForNextMeeting(VotingPeriodViewModel dates)
        {
            var newMeeting = GetRepository<Meeting>().Get(dates.MeetingId);

            var meetingDatesHelper = new MeetingDatesHelper(newMeeting);
            meetingDatesHelper.Check(dates);

            var newVotingPeriod = new VotingPeriod(
                dates.VotingPeriodStartDate,
                dates.VotingPeriodEndDate,
                dates.VotingAssociationEndDate,
                dates.MeetingId);

            GetRepository<VotingPeriod>().Save(newVotingPeriod);

            AddDocumentsToVotingPeriod(newVotingPeriod);

            return newVotingPeriod;
        }

        private void AddDocumentsToVotingPeriod(VotingPeriod votingPeriod)
        {
            var voteableChangeProposal = GetVoteableChangeProposals(votingPeriod).ToList();
            var documentVotingLinks = voteableChangeProposal.Select(cp =>
                new RevisionVotingPeriodLink(cp.GetLatestPublishedRevision(), votingPeriod));
            GetRepository<RevisionVotingPeriodLink>().Save(documentVotingLinks);
        }

        private IEnumerable<ChangeProposal> GetVoteableChangeProposals(VotingPeriod votingPeriod)
        {
            var voteableChangeProposal = GetRepository<ChangeProposal>()
                .Get(
                    cp => cp.Revisions.FirstOrDefault().Meeting.Group.Id == votingPeriod.Meeting.Group.Id &&
                          cp.Revisions.OrderByDescending(r => r.RevisionNumber).FirstOrDefault().Status ==
                          RevisionStatus.Approved &&
                          cp.Movements.OrderByDescending(m => m.MovedTime)
                              .ThenByDescending(m => m.Section.MovementOrder)
                              .FirstOrDefault()
                              .Section.VoteFrom);
            return voteableChangeProposal;
        }

        /// <summary>
        /// Returns whether all meeting actions are closed for the given meeting
        /// as the meeting cannot be closed unless all Record of Meeting Actions have been discussed.
        /// </summary>
        /// <param name="meetingId">The Id of the meeting to return Report Meeting Actions for.</param>
        /// <returns>True if all the Report Actions are closed.</returns>
        private bool AreAllMeetingActionsDiscussed(int meetingId)
        {
            return GetRepository<RecordAgendaItem>()
                .Get(r => r.RecordSectionHeader.Record.Meeting.Id == meetingId)
                .Any(a => a.AllDiscussed == false) == false;
        }

        /// <summary>
        /// Checks (for the given meeting group) to see whether there is a meeting that is newer than the current meeting, if so
        /// then return true.
        /// </summary>
        /// <param name="id">The Id of the meeting to check against (the meeting that is going to be closed).</param>
        /// <returns>True for a newer meeting being in existence.</returns>
        private bool HasANewMeetingBeenOpened(int id)
        {
            var group = GetRepository<Meeting>()
                .Get().FirstOrDefault(m => m.Id == id)
                .Group;

            return GetRepository<Meeting>()
                .Get(m => m.Group.Id == group.Id)
                .Where(m => m.Status == MeetingStatus.Planned)
                .Any();
        }
    }
}
