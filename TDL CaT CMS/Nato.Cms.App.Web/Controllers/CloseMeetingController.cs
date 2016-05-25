using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.App.Web.Extensions;

namespace Nato.Cms.App.Web.Controllers
{
    public class CloseMeetingController : CmsController
    {
        public CloseMeetingController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        [HttpGet]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        public ActionResult Close(int id)
        {
            var returnable = default(ActionResult);
            if (!AreAllMeetingActionsClosed(id) || !HasANewMeetingBeenOpened(id))
            {
                returnable = RedirectToAction("CloseMeeting", new { id = id });
            }
            else
            {
                var viewModel = new CloseMeetingViewModel
                {
                    Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == id),
                    EndDate = DateTime.Today.ToShortDateString(),
                    VotingPeriod = GetRepository<VotingPeriod>().Get().FirstOrDefault(vp => vp.Meeting.Id == id)
                };
                returnable = View(viewModel);
            }

            return returnable;
        }

        private void ValidateCloseMeetingViewModel(CloseMeetingViewModel viewModel)
        {
            if (viewModel.VotingPeriodEndDate <= viewModel.VotingPeriodStartDate)
            {
                ModelState.AddModelError(nameof(viewModel.VotingPeriodEndDate), "Voting Period End Date must be after the Voting Period Start Date.");
            }

            try
            {
                var nextMeeting = GetGroupsNextMeeting(viewModel.Meeting.Id);
                var meetingDatesHelper = new MeetingDatesHelper();
                meetingDatesHelper.SetMeeting(nextMeeting);

                meetingDatesHelper.Check(viewModel);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
            }
        }

        /// <summary>
        /// The post back from the meeting closure.
        /// </summary>
        /// <param name="viewModel">Containing the meeting id and the close date for the meetings voting period.</param>
        /// <returns>The same view if the model state is not valid. Success view is it is.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("MeetingId", GroupIdSource.MeetingId)]
        [RequireGroupPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        public ActionResult Close(CloseMeetingViewModel viewModel)
        {

            viewModel.Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == viewModel.MeetingId);
            viewModel.VotingPeriodStartDate = viewModel.Meeting.End.AddDays(1);
            ValidateCloseMeetingViewModel(viewModel);

            var errorMessage =
                "The system was unable to close the Meeting. If problems persist contact system support. Error reference: ";

            var oldMeeting = viewModel.MeetingId;
            var result = default(ActionResult);

            if (viewModel.Meeting.Group is CapabilityTeam &&
                GetListOfChangeProposalsWithNoMovements(viewModel.Meeting).Any())
            {
                result = View("CloseMeeting", viewModel);
            }
            else
            {
                if (ModelState.IsValid)
                {
                    using (var transaction = GetRepository<Meeting>().BeginTransaction())
                    {
                        try
                        {
                            CopyOverChangeProposalsToNewMeeting(viewModel.Meeting.Id, viewModel.EndDate);
                            CreateNewMeetingAgenda(viewModel.Meeting.Id);
                            var newMeeting = GetGroupsNextMeeting(viewModel.Meeting.Id);

                            viewModel.NewMeetingNumber = newMeeting.Number;
                            viewModel.NewMeetingId = newMeeting.Id;
                            viewModel.Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == oldMeeting);
                            viewModel.Meeting.Close();
                            GetRepository<Meeting>().Save(viewModel.Meeting);
                            newMeeting.Status = MeetingStatus.Open;
                            GetRepository<Meeting>().Save(newMeeting);

                            var votingPeriodViewModel = new VotingPeriodViewModel();
                            if (viewModel.Meeting.Group is CapabilityTeam)
                            {
                                votingPeriodViewModel = new VotingPeriodViewModel
                                {
                                    MeetingId = newMeeting.Id,
                                    VotingPeriodEndDate = viewModel.VotingPeriodEndDate,
                                    VotingPeriodStartDate = viewModel.VotingPeriodStartDate,
                                    VotingAssociationEndDate = viewModel.VotingAssociationEndDate
                                };
                                viewModel.VotingPeriod = CreateVotingPeriodForNextMeeting(votingPeriodViewModel);
                            }
                            result = View("Success", viewModel);
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            var logId = Logger.LogUnhandledException(ex);
                            ModelState.AddModelError(string.Empty, ex.Message + " " + errorMessage + logId);
                            viewModel = RebuildViewModel(viewModel);
                            viewModel.Errors.Add(logId.ToString());
                            result = View("CloseMeeting", viewModel);
                        }
                    }
                }
                else
                {
                    viewModel = RebuildViewModel(viewModel);
                    result = View("CloseMeeting", viewModel);
                }
            }

            return result;
        }

        /// <summary>
        /// Validate the Close Meeting view model. If errors have occurred, add them to the model state.
        /// </summary>
        /// <param name="viewModel">View model to validate.</param>
        private void ValidateCloseMeetingViewModel(CloseMeetingViewModel viewModel)
        {
            if (viewModel.VotingPeriodEndDate <= viewModel.VotingPeriodStartDate)
            {
                ModelState.AddModelError(nameof(viewModel.VotingPeriodEndDate), "Voting Period End Date must be after the Voting Period Start Date.");
            }

            try
            {
                var nextMeeting = GetGroupsNextMeeting(viewModel.Meeting.Id);
                var meetingDatesHelper = new MeetingDatesHelper();
                meetingDatesHelper.SetMeeting(nextMeeting);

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
            return new CloseMeetingViewModel
            {
                Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == viewModelToRebuild.Meeting.Id),
                EndDate = DateTime.Today.ToShortDateString(),
                VotingPeriod =
                                    GetRepository<VotingPeriod>()
                                        .Get()
                                        .FirstOrDefault(vp => vp.Meeting.Id == viewModelToRebuild.Meeting.Id),
                ChangeProposalsWithNoMovementsThisMeeting =
                                    GetListOfChangeProposalsWithNoMovements(viewModelToRebuild.Meeting),
                AllReportActionsClosed = AreAllMeetingActionsClosed(viewModelToRebuild.Meeting.Id),
                ANewMeetingHasBeenOpened = HasANewMeetingBeenOpened(viewModelToRebuild.Meeting.Id),
                VotingPeriodStartDate = viewModelToRebuild.VotingPeriodStartDate
            };
        }

        /// <summary>
        /// Gets the new meeting and creates an agenda based on it.
        /// </summary>
        /// <param name="previousMeetingId"></param>
        private void CreateNewMeetingAgenda(int previousMeetingId)
        {
            var recordOfMeeting = GetRepository<Report>().Get(r => r.Meeting.Id == previousMeetingId).FirstOrDefault();
            var nextMeeting = GetGroupsNextMeeting(previousMeetingId);
            CreateAgendaObject(nextMeeting);
            CreateAgenda(nextMeeting, recordOfMeeting.ReportSectionHeaders);
        }

        /// <summary>
        /// Creates the new agenda for the meeting.
        /// Only those items that are stated as either "not deleted" or "carry over" are carried over to the new Agenda.
        /// </summary>
        /// <param name="nextMeeting">The new meeting for the group.</param>
        /// <param name="reportSectionHeaders">The record of meeting from the last meeting.</param>
        private void CreateAgenda(Meeting nextMeeting, ICollection<ReportSectionHeader> reportSectionHeaders)
        {
            foreach (var reportSectionHeader in reportSectionHeaders.Where(r => r.AddToNextAgenda == true))
            {
                var sectionHeader = new SectionHeader
                {
                    MeetingId = nextMeeting.Id,
                    Name = reportSectionHeader.Name,
                    Position = reportSectionHeader.Position
                };
                GetRepository<SectionHeader>().Save(sectionHeader);

                foreach (
                    var reportAgendaItem in reportSectionHeader.ReportAgendaItems.Where(r => r.AddToNextAgenda == true))
                {
                    var agendaItem = new AgendaItem
                    {
                        SectionHeaderId = sectionHeader.Id,
                        Name = reportAgendaItem.Name,
                        Position = reportAgendaItem.Position
                    };
                    GetRepository<AgendaItem>().Save(agendaItem);

                    // references.
                    foreach (var reference in reportAgendaItem.ReportReferences.Where(r => r.IsDeleted == false))
                    {
                        var agendaReference = new AgendaReferences
                        {
                            AgendaItemId = agendaItem.Id,
                            Position = reference.Order,
                            RevisionId = reference.RevisionId,
                            IntroducedAtMeeting = reference.IntroducedAtMeeting
                        };
                        GetRepository<AgendaReferences>().Save(agendaReference);
                    }

                    // actions.
                    foreach (var action in reportAgendaItem.ReportActions.Where(r => r.AddToNextAgenda == true))
                    {
                        var agendaAction = new AgendaAction
                        {
                            Agenda_Item_Id = agendaItem.Id,
                            Position = action.Order,
                            Description = action.Description,
                            IntroducedAtMeeting = action.IntroducedAtMeeting
                        };
                        GetRepository<AgendaAction>().Save(agendaAction);
                    }

                    // action items.
                    var recordOfMeetingActionItems = GetRepository<MeetingActionItem>()
                        .Get(ai => ai.ReportAgendaItem.Id == reportAgendaItem.Id && ai.OpenClosed);

                    foreach (var recordOfMeetingActionItem in recordOfMeetingActionItems)
                    {
                        var actionItem = new MeetingActionItem
                        {
                            AgendaItemId = agendaItem.Id,
                            Deadline = recordOfMeetingActionItem.Deadline,
                            Description = recordOfMeetingActionItem.Description,
                            SilenceProcedure = recordOfMeetingActionItem.SilenceProcedure,
                            ActionItemId = recordOfMeetingActionItem.ActionItemId,
                            MeetingId = nextMeeting.Id,
                            All = recordOfMeetingActionItem.All,
                            Status = recordOfMeetingActionItem.Status,
                            CarryOver = recordOfMeetingActionItem.CarryOver,
                            OpenClosed = recordOfMeetingActionItem.OpenClosed,
                            IntroducedAtMeeting = recordOfMeetingActionItem.IntroducedAtMeeting
                        };
                        GetRepository<MeetingActionItem>().Save(actionItem);
                        var agendaNationsHelper = new AgendaNationsHelper(UnitOfWork);
                        agendaNationsHelper.CarryOverRecordOfMeetingActionItemsNations(
                            recordOfMeetingActionItem,
                            actionItem);
                    }
                }
            }
        }

        /// <summary>
        /// Creates the new agenda for the meeting.
        /// </summary>
        /// <param name="nextMeeting">
        /// </param>
        private void CreateAgendaObject(Meeting nextMeeting)
        {
            var agenda = new Agenda
            {
                MeetingId = nextMeeting.Id
            };
            GetRepository<Agenda>().Save(agenda);
        }

        /// <summary>
        /// Gets the next meeting by selecting the top date from a list of groups meetings.
        /// Handles the idea of there being many pending meeting for a group.
        /// </summary>
        /// <param name="meetingId">The previous meeting for a group.</param>
        /// <returns>The latest meeting for a group.</returns>
        [RequireGroupPermission(Permission.MeetingsManage, "meetingId", GroupIdSource.MeetingId)]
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
                            .First();
                    });

            return returnValue;
        }

        /// <summary>
        /// Copy over the change proposals that have not reached F to the new meeting.
        /// </summary>
        private void CopyOverChangeProposalsToNewMeeting(int meetingId, string movedTime)
        {
            var validSectionIds = GetRepository<Section>()
                .Get(s => s.Name == "B" || s.Name == "C" || s.Name == "D" || s.Name == "E" || s.Name == "H")
                .Select(s => s.Id);

            var activeChangeProposals = GetRepository<Movement>()
                .Get(movement => movement.Meeting.Id == meetingId)
                .GroupBy(movement => movement.ChangeProposal.Id)
                .Select(
                    eh => eh.OrderByDescending(wuh => wuh.MovedTime)
                        .FirstOrDefault())
                .Where(movement => validSectionIds.Contains(movement.Section.Id))
                .Select(movement => movement.ChangeProposal);

            var meeting = GetRepository<Meeting>().Get(meetingId);

            foreach (var changeProposal in activeChangeProposals)
            {
                var movement = new Movement(changeProposal, changeProposal.CurrentSection(), meeting);
                GetRepository<Movement>().Save(movement);
            }
        }

        /// <summary>
        /// Given a Meeting Id, close a meeting.
        /// - Check that all Meeting Actions are closed.
        /// - Check that all active Change Proposals have a Movement Record.
        /// - The Next Meeting has been entered.
        /// </summary>
        /// <param name="id">The meeting to be closed.</param>
        /// <returns>Model containing validation information.</returns>
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireGroupPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        public ActionResult CloseMeeting(int id)
        {
            var viewModel = new CloseMeetingViewModel();
            var meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == id);

            var nextMeeting = GetNextMeeting(meeting.Group);

            var votingDateHelper = new MeetingDatesHelper();
            votingDateHelper.SetMeeting(nextMeeting);
            var meetingDates = votingDateHelper.GetDates();

            viewModel.Meeting = meeting;
            viewModel.MeetingId = meeting.Id;
            viewModel.AllReportActionsClosed = AreAllMeetingActionsClosed(id);
            viewModel.ANewMeetingHasBeenOpened = HasANewMeetingBeenOpened(id);
            viewModel.VotingPeriodStartDate = meeting.End.AddDays(1);

            if (meeting.Group is CapabilityTeam)
            {
                viewModel.ChangeProposalsWithNoMovementsThisMeeting = GetListOfChangeProposalsWithNoMovements(meeting);
            }

            if (viewModel.ANewMeetingHasBeenOpened)
            {
                viewModel.VotingPeriodEndDate = meetingDates.EndVoting;
                viewModel.VotingAssociationEndDate = meetingDates.EndAssociation;
            }

            return View(viewModel);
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

            if (meeting.Group is CapabilityTeam)
            {
                // get the voting period for the meeting
                var votingPeriodForTheMeeting = GetRepository<VotingPeriod>()
                    .Get(vp => vp.Meeting.Id == meeting.Id)
                    .FirstOrDefault();

                // get all vote-able change proposals for a meeting
                var votableChangeProposalsForAMeeting = GetVoteableChangeProposals(votingPeriodForTheMeeting);

                // check all change proposals for a movement record.
                foreach (var changeProposal in votableChangeProposalsForAMeeting)
                {
                    var movementsThisMeeting = changeProposal.Movements
                        .Where(m => m.Meeting.Id == meeting.Id);
                    if (movementsThisMeeting.Count() == 0)
                    {
                        changeProposalsWithNoMovementsThisMeeting.Add(changeProposal);
                    }
                }
            }

            return changeProposalsWithNoMovementsThisMeeting;
        }

        /// <summary>
        /// Determined whether a voting period exists for the current meeting.
        /// </summary>
        /// <param name="id">The id of the meeting</param>
        /// <returns>true if exists, else false</returns>
        private VotingPeriod CreateVotingPeriodForNextMeeting(VotingPeriodViewModel dates)
        {
            var newMeeting = GetRepository<Meeting>().Get(dates.MeetingId);

            var meetingDatesHelper = new MeetingDatesHelper();

            meetingDatesHelper.SetMeeting(newMeeting);

            meetingDatesHelper.Check(dates);

            var newVotingPeriod = new VotingPeriod(
                dates.VotingPeriodStartDate,
                dates.VotingPeriodEndDate,
                dates.VotingAssociationEndDate,
                dates.MeetingId);

            newVotingPeriod.ActivatePeriod();

            GetRepository<VotingPeriod>().Save(newVotingPeriod);

            AddDocumentsToVotingPeriod(newVotingPeriod);

            return newVotingPeriod;
        }

        private void AddDocumentsToVotingPeriod(VotingPeriod votingPeriod)
        {
            var voteableChangeProposal = GetVoteableChangeProposals(votingPeriod).ToList();
            var documentVotingLinks =
                voteableChangeProposal.Select(
                    cp =>
                        new DocumentVotingLink(
                            cp.GetLatestRevision().Id,
                            votingPeriod.Id,
                            votingPeriod.PeriodStart,
                            votingPeriod.PeriodEnd));
            GetRepository<DocumentVotingLink>().Save(documentVotingLinks);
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

        private Meeting GetNextMeeting(Group group)
        {
            var nextMeeting = GetRepository<Meeting>()
                .Get(m => (m.Status == MeetingStatus.Planned) && (m.Group.Id == group.Id))
                .OrderByDescending(m => m.Start)
                .FirstOrDefault();

            return nextMeeting;
        }

        /// <summary>
        /// Returns whether all meeting actions are closed for the given meeting
        /// as the meeting cannot be closed unless all Record of Meeting Actions have been discussed.
        /// </summary>
        /// <param name="id">The Id of the meeting to return Report Meeting Actions for.</param>
        /// <returns>True if all the Report Actions are closed.</returns>
        private bool AreAllMeetingActionsClosed(int id)
        {
            var result = true;
            var reportActions = GetRepository<ReportAction>()
                .Get(r => r.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id == id)
                .Select(a => a.Status == "Revisited" || a.Status == "Discussed");
            if (reportActions.Contains(false))
            {
                result = false;
            }

            return result;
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
