using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for meeting views
    /// </summary>
    public class MeetingController : StandardMvcControllerBase<MeetingViewModel, Meeting>
    {
        private readonly MeetingModelConverter m_meetingModelConverter;

        public MeetingController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            m_meetingModelConverter = new MeetingModelConverter();
        }

        /// <summary>
        /// Returns meetings for specified group
        /// </summary>
        /// <param name="id">Id of the group to manage meetings for</param>
        /// <returns>Index view </returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var group = GetRepository<Group>().Get(id);
                var currentMeeting = GetGroupCurrentMeetingIfExists(group);
                var viewModel = new MeetingListViewModel { GroupId = @group.Id, GroupName = @group.Name };
                view = View("Index", viewModel);
                var meetingsForGroup = GetRepository<Meeting>().Get(group);
                viewModel.Meetings = meetingsForGroup.Select(ConvertToViewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Gets the current group for a meeting if it exists.
        /// </summary>
        /// <param name="group">The group to get the current meeting of.</param>
        /// <returns>The current meeting, or null if one doesn't exist.</returns>
        private Meeting GetGroupCurrentMeetingIfExists(Group group)
        {
            var currentMeeting = default(Meeting);

            try
            {
                currentMeeting = group.CurrentMeeting;
            }
            catch (NoCurrentMeetingException)
            {
            }

            // Do nothing, leave currentMeeting null.
            return currentMeeting;
        }

        /// <summary>
        /// Conversion from meeting entity to view model.
        /// </summary>
        /// <returns>Meeting view model</returns>
        protected override MeetingViewModel ConvertToViewModel(Meeting meeting)
        {
            var report = GetRepository<Report>().Get(r => r.Meeting.Id == meeting.Id);
            return m_meetingModelConverter.ConvertToViewModel(meeting, report);
        }

        /// <summary>
        /// Returns a view for creating new meetings
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id")]
        [GroupSideBar("id")]
        public ActionResult New(int id)
        {
            var model = GenerateNewMeetingModel(id);
            var view = PrepareNewView(model);
            return view;
        }

        private MeetingViewModel GenerateNewMeetingModel(int id)
        {
            var suggestedNumber = GetSuggestedNextMeetingNumber(id);

            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());

            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members =
                    releasabilityMembersHelper.PopulateCommunityNations(
                        new ReleasabilityMembersViewModel(),
                        GetRepository<Community>().GetNatoCommunity(),
                        GetCurrentUser().Nationality)
            };

            var model = new MeetingViewModel
            {
                Number = suggestedNumber,
                GroupId = id,
                Start = DateTime.UtcNow,
                End = DateTime.UtcNow.AddDays(1),
                Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList(),
                OriginatorsChoice = originatorsChoiceViewModelModal,
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice()
            };
            return model;
        }

        /// <summary>
        /// Override the New method so we can use attributes on it.
        /// Sets the meeting status to planned and then proceeds to save.
        /// If the meeting end date is less than or equal to the current time then the meeting <see cref="Status"/>
        /// is set to Closed. Else, the meeting is set to Planned.
        /// </summary>
        /// <param name="model">The view model to pass to the base New method.</param>
        /// <returns>Result of inherited classes New method.</returns>
        [HttpPost]
        [GroupSideBar("id")]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "GroupId")]
        public override ActionResult New(MeetingViewModel model)
        {
            model.MeetingState = model.End.Date > DateTime.UtcNow.Date ? MeetingStatus.Planned : MeetingStatus.Closed;

            // Is set up with the error if the model state is not valid.
            var returnValue = base.New(model);

            if (ModelState.IsValid)
            {
                model.Id = NewEntityId;
                SaveReleasability(model);
            }

            return returnValue;
        }

        /// <summary>
        /// Suggests the next meeting number based on the number of the latest scheduled meeting
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private int GetSuggestedNextMeetingNumber(int groupId)
        {
            int suggestedNumber = 1;
            var group = GetRepository<Group>().Get(groupId);
            var meetingsForGroup = GetRepository<Meeting>().Get(group);
            var latestScheduledMeeting = meetingsForGroup.OrderByDescending(m => m.End).FirstOrDefault();

            if (latestScheduledMeeting != null && !latestScheduledMeeting.Equals(default(Meeting)))
            {
                suggestedNumber = latestScheduledMeeting.Number + 1;
            }

            return suggestedNumber;
        }

        /// <summary>
        /// Converts the model into an entity
        /// </summary>
        /// <param name="model">Model to convert</param>
        /// <returns>converted entity</returns>
        protected override Meeting ConvertToDomainModel(MeetingViewModel model)
        {
            model.Start = model.Start.ChangeKindToUTC();
            model.End = model.End.ChangeKindToUTC();
            var group = GetRepository<Group>().Get(model.GroupId);
            var newMeeting = new Meeting(model.Number, model.Start, model.End, group, model.Id)
            {
                Host = model.HostId != null ? GetRepository<DocumentOwner>().Get(model.HostId.Value) : null,
                Location = model.Location,
                Status = model.MeetingState
            };
            return newMeeting;
        }

        /// <summary>
        /// Prepares the update view for the update actions
        /// </summary>
        /// <param name="model">Model to attached to view</param>
        /// <returns>Prepared update view</returns>
        protected override ActionResult PrepareUpdateView(MeetingViewModel model)
        {
            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());

            model.AvailableHosts = BuildAvailableHostsSelectList();
            model.Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList();
            model.OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice();

            var agendaReleasability =
                GetRepository<AgendaReleasability>().Get(r => r.Meeting.Id == model.Id).FirstOrDefault();

            var releasability = agendaReleasability.Releasability;
            model.ReleasabilityId = releasability.Id;

            if (releasability.OriginatorsChoice)
            {
                var releasabilities = model.Releasabilities.ToList();
                releasabilities.Insert(
                    0,
                    new SelectListItem()
                    {
                        Value = model.ReleasabilityId.ToString(),
                        Text = releasability.DisplayName,
                        Selected = true
                    });
                model.Releasabilities = new SelectList(releasabilities, "Value", "Text");
            }

            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members =
                    releasabilityMembersHelper.PopulateCommunityNations(
                        new ReleasabilityMembersViewModel(),
                        GetRepository<Community>().GetNatoCommunity(),
                        GetCurrentUser().Nationality)
            };

            model.OriginatorsChoice = originatorsChoiceViewModelModal;

            model.AvailableHosts = BuildAvailableHostsSelectList();

            var view = View("Update", model);
            return view;
        }

        /// <summary>
        /// Overrides the base Update method so we can use attributes on it.
        /// </summary>
        /// <param name="id">ID of the meeting to update.</param>
        /// <returns>Base classes Update method result.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// Returns whether the option to open the meeting should be given in JSON form.
        /// </summary>
        /// <param name="id">The Id of the meeting to check.</param>
        /// <returns>True if the meeting is the next logical meeting to open and there are no open meetings for that group.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        public JsonResult CheckIfMeetingCanBeOpened(int id)
        {
            return Json(new { OpenMeeting = ShouldMeetingBeOpened(id) }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Given a meeting Id, check if there are any open meetings in the group, and if there are none,
        /// check if that meeting is the next logical meeting to be opened.
        /// </summary>
        /// <param name="id">Meeting Id to check.</param>
        /// <returns>If the meeting is the next logical meeting to be opened, then return true.</returns>
        private bool ShouldMeetingBeOpened(int id)
        {
            var returnValue = false;
            var group = GetRepository<Meeting>().Get(id).Group;
            var openMeetings = GetRepository<Meeting>()
                .Get(m => m.Group.Id == group.Id)
                .Where(m => m.Status == MeetingStatus.Open);
            if (openMeetings.Count() == 0)
            {
                var meetingThatCanBeOpened = GetRepository<Meeting>()
                    .Get(m => m.Group.Id == group.Id)
                    .Where(m => m.Status == MeetingStatus.Planned)
                    .OrderBy(m => m.Start)
                    .FirstOrDefault();

                returnValue = meetingThatCanBeOpened.Id == id;
            }

            return returnValue;
        }

        /// <summary>
        /// If the meeting meets the criteria for being opened <see cref="ShouldMeetingBeOpened(int)"/>
        /// then the view for setting the end date for that meetings Voting Period is returned to the user.
        /// </summary>
        /// <param name="id">The Id of the meeting to be opened.</param>
        /// <returns>View for editing that meetings Voting Period.</returns>
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        [HttpGet]
        public ActionResult CreateVotingPeriodForMeeting(int id)
        {
            var returnValue = default(ActionResult);

            // Fetch the meeting.
            var meeting = GetRepository<Meeting>().Get(id);

            // Check whether the meeting can be opened.
            if (ShouldMeetingBeOpened(meeting.Id))
            {
                // Is it a capability team, as their meetings require a voting period.
                if (meeting.Group is CapabilityTeam)
                {
                    // Generate the default voting period dates for the meeting.
                    var votingDateHelper = new MeetingDatesHelper(meeting);
                    var meetingDates = votingDateHelper.GetDefaultDates();

                    // Populate the view model for the voting period.
                    var votingPeriodViewModel = BuildVotingPeriodViewModelFromMeeting(meeting);
                    votingPeriodViewModel.VotingAssociationEndDate = meetingDates.VotingAssociationEndDate;
                    votingPeriodViewModel.VotingPeriodEndDate = meetingDates.VotingPeriodEndDate;

                    // Provide the user the option to customise the voting period dates.
                    returnValue = View("CreateVotingPeriodForMeeting", votingPeriodViewModel);
                }
                else
                {
                    // Open the meeting.
                    OpenMeeting(meeting.Id);

                    // Move onto the meeting agenda management screen.
                    returnValue = RedirectToAction("Manage", "Agenda", new { id = meeting.Id });
                }
            }
            else
            {
                // Return to the meeting management screen.
                returnValue = RedirectToAction("Index", new { id = meeting.Group.Id });
            }

            return returnValue;
        }

        /// <summary>
        /// Once the date of the Voting Period end has been chosen by the user, the request comes into here.
        /// The Voting Period for that meeting is then created, then the meeting <see cref="Meeting.Status"/> is set.
        /// There is yet another check to ensure that this meeting meets the criteria for being opened.
        /// </summary>
        /// <param name="viewModel">Containing both the Meeting Id and the Voting Period start and end dates.</param>
        /// <returns>Back to the Manage Meeting view if no errors are found, else back to the CreateVotingPeriodForMeeting view.</returns>
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", GroupIdSource.MeetingId)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateVotingPeriodForMeeting(VotingPeriodViewModel viewModel)
        {
            var returnValue = default(ActionResult);

            // Fetch the meeting.
            var meeting = GetRepository<Meeting>().Get(viewModel.MeetingId);

            try
            {
                // Check whether the meeting can be opened.
                if (ShouldMeetingBeOpened(meeting.Id))
                {
                    try
                    {
                        // Check that the user provided dates are valid.
                        var datesHelper = new MeetingDatesHelper(meeting);
                        datesHelper.Check(viewModel);

                        // Create the voting period for the meeting.
                        CreateVotingPeriod(viewModel);

                        // Open the meeting.
                        OpenMeeting(meeting.Id);

                        // Return to the meeting management screen.
                        returnValue = RedirectToAction("Index", new { id = meeting.Group.Id });
                    }
                    catch (ModelInvalidException exception)
                    {
                        ModelState.AddModelErrors(exception.ModelErrors);
                        throw;
                    }
                }
                else
                {
                    throw new Exception();
                }
            }
            catch (Exception)
            {
                var votingPeriodViewModel = BuildVotingPeriodViewModelFromMeeting(meeting);
                votingPeriodViewModel.VotingAssociationEndDate = viewModel.VotingAssociationEndDate;
                votingPeriodViewModel.VotingPeriodEndDate = viewModel.VotingPeriodEndDate;

                // Return to the voting period creation screen to show the errors.
                returnValue = View("CreateVotingPeriodForMeeting", votingPeriodViewModel);
            }

            return returnValue;
        }

        /// <summary>
        /// Opens a Voting Period for a given meeting. Checks to see if a voting period already exists for a meeting.
        /// Sets the end date to the end of the day (59:59:59).
        /// </summary>
        /// <param name="newVotingPeriod">Containing the Start, End and Meeting Id.</param>
        private void CreateVotingPeriod(VotingPeriodViewModel newVotingPeriod)
        {
            var votingPeriod =
                GetRepository<VotingPeriod>().Get().FirstOrDefault(v => v.Meeting.Id == newVotingPeriod.MeetingId);

            if (votingPeriod == null)
            {
                votingPeriod = new VotingPeriod(
                    newVotingPeriod.VotingPeriodStartDate,
                    newVotingPeriod.VotingPeriodEndDate,
                    newVotingPeriod.VotingAssociationEndDate,
                    newVotingPeriod.MeetingId);
            }
            else
            {
                votingPeriod.ChangePeriodStart(newVotingPeriod.VotingPeriodStartDate);
                votingPeriod.ChangePeriodEnd(newVotingPeriod.VotingPeriodEndDate);
            }

            GetRepository<VotingPeriod>().Save(votingPeriod);
        }

        /// <summary>
        /// Sets a Meeting's status to open.
        /// </summary>
        /// <param name="meetingId">The Meeting to change status of.</param>
        private void OpenMeeting(int meetingId)
        {
            var meetingToOpen = GetRepository<Meeting>().Get(meetingId);
            meetingToOpen.Status = MeetingStatus.Open;
            GetRepository<Meeting>().Save(meetingToOpen);
        }

        /// <summary>
        /// Updates the meeting in the database
        /// </summary>
        /// <param name="model">Model to update meeting with</param>
        /// <returns>Appropriate view depending on result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        public override ActionResult Update(MeetingViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                model.MeetingState = model.End.Date >= DateTime.UtcNow.Date
                    ? MeetingStatus.Planned
                    : MeetingStatus.Closed;
                try
                {
                    var meetingToUpdate = GetRepository<Meeting>().Get(model.Id);

                    var meeting = new Meeting(
                        meetingToUpdate.Number,
                        model.Start,
                        model.End,
                        meetingToUpdate.Group,
                        meetingToUpdate.Id);
                    meeting.Status = model.MeetingState;

                    var meetingDatesHelper = new MeetingDatesHelper(meeting);

                    var meetingDates = meetingDatesHelper.GetDefaultDates();

                    // if the meeting end date has been changed, then the voting association
                    // and the voting period end dates need to be changed to their defaults.
                    if (model.Start.Date != meetingToUpdate.Start.Date)
                    {
                        ResetVotableDocumentsEndDates(model, meetingDates);
                        if (meetingToUpdate.Group is CapabilityTeam && meetingToUpdate.Status == MeetingStatus.Open)
                        {
                            ResetVotingPeriod(model, meetingDates);
                        }
                    }

                    meetingToUpdate.ChangesDates(model.Start, model.End);
                    meetingToUpdate.Host = model.HostId != null
                        ? GetRepository<DocumentOwner>().Get(model.HostId.Value)
                        : null;
                    meetingToUpdate.Location = model.Location;
                    meetingToUpdate.Number = model.Number;

                    GetRepository<Meeting>().Save(meetingToUpdate);
                    SaveReleasability(model);
                    if (meetingToUpdate.Status == MeetingStatus.Planned || !(meetingToUpdate.Group is CapabilityTeam))
                    {
                        view = PrepareUpdateActionSuccessRedirect(model);
                    }
                    else
                    {
                        view = ChangeVotingDates(model);
                    }
                }
                catch (Exception ex)
                {
                    view = PrepareUpdateView(model);
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            else
            {
                view = PrepareUpdateView(model);
            }

            return view;
        }

        /// <summary>
        /// Edit an open Meeting's Voting Period.
        /// </summary>
        private ActionResult ChangeVotingDates(MeetingViewModel viewModel)
        {
            var votingPeriod = GetRepository<VotingPeriod>().Get(vp => vp.Meeting.Id == viewModel.Id).FirstOrDefault();

            var model = new VotingPeriodViewModel
            {
                VotingAssociationEndDate = votingPeriod.VotingAssociationDate,
                VotingPeriodEndDate = votingPeriod.PeriodEnd,
                VotingPeriodStartDate = votingPeriod.PeriodStart,
                MeetingId = viewModel.Id,
                MeetingNumber = votingPeriod.Meeting.Number,
                GroupId = viewModel.GroupId
            };

            return View("ChangeVotingDates", model);
        }

        /// <summary>
        /// If there is an issue with the dates, then this is the view that is returned with the error.
        /// </summary>
        /// <param name="viewMode"></param>
        /// <returns></returns>
        [GroupSideBar("GroupId")]
        public ActionResult ErrorWithVotingDates(VotingPeriodViewModel viewMode)
        {
            var meeting = GetRepository<Meeting>().Get(viewMode.MeetingId);

            ViewBag.Error = "Meeting Dates Invalid!";
            ViewBag.VotingError = string.Format(
                "The Voting Period cannot end after the Meeting start date: {0}",
                meeting.Start.ToShortDateString());
            ViewBag.PeriodError = "Document Association must end before the Voting Period end date";

            return View("ChangeVotingDates", viewMode);
        }

        /// <summary>
        /// If a Meeting exists, then this is the action that is used to edit the voting dates.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        public RedirectToRouteResult EditVotingPeriod(VotingPeriodViewModel viewModel)
        {
            var view = default(RedirectToRouteResult);

            var meeting = GetRepository<Meeting>().Get(viewModel.MeetingId);

            try
            {
                var dateHelper = new MeetingDatesHelper(meeting);
                dateHelper.Check(viewModel);

                var votingPeriod = GetRepository<VotingPeriod>().Get(vp => vp.Meeting.Id == meeting.Id).FirstOrDefault();
                votingPeriod.ChangePeriodEnd(viewModel.VotingPeriodEndDate);
                votingPeriod.ChangeVotingAssociationEnd(viewModel.VotingAssociationEndDate);
                GetRepository<VotingPeriod>().Save(votingPeriod);

                view = RedirectToAction("Index", new { id = viewModel.GroupId });
            }
            catch (ModelInvalidException)
            {
                view = RedirectToAction("ErrorWithVotingDates", viewModel);
            }

            return view;
        }

        /// <summary>
        /// Only get the documents that have not had their voting end date changed from the default
        /// and update these to reflect the new default date as set by the
        /// </summary>
        private void ResetVotableDocumentsEndDates(MeetingViewModel model, MeetingDatesViewModel meetingDates)
        {
            var votingPeriod = GetVotingPeriodForMeeting(model);
            var votingDocumentLink = GetRepository<DocumentVotingLink>()
                .Get(dvl => dvl.Revision.Meeting.Id == model.Id)
                .Where(dvl => dvl.VotingEnded.Date == votingPeriod.PeriodEnd.Date);
            foreach (var documentLink in votingDocumentLink)
            {
                documentLink.ChangeVotingEnd(meetingDates.VotingPeriodEndDate);
                GetRepository<DocumentVotingLink>().Save(documentLink);
            }
        }

        /// <summary>
        /// Reset the voting period end date when the meeting end date is changed.
        /// </summary>
        private void ResetVotingPeriod(MeetingViewModel model, MeetingDatesViewModel meetingDates)
        {
            var votingPeriod = GetVotingPeriodForMeeting(model);
            votingPeriod.ChangePeriodEnd(meetingDates.VotingPeriodEndDate);
            votingPeriod.ChangeVotingAssociationEnd(meetingDates.VotingAssociationEndDate);
            GetRepository<VotingPeriod>().Save(votingPeriod);
        }

        /// <summary>
        /// Get the Voting Period for a Meeting.
        /// </summary>
        private VotingPeriod GetVotingPeriodForMeeting(MeetingViewModel model)
        {
            var votingPeriod = GetRepository<VotingPeriod>()
                .Get(vp => vp.Meeting.Id == model.Id)
                .FirstOrDefault();
            return votingPeriod;
        }

        private void SaveReleasability(MeetingViewModel model)
        {
            if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
            {
                var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                    GetRepository<Community>(),
                    GetRepository<Nation>());
                var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                    .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
            }

            var releasability = GetRepository<AgendaReleasability>().Get(m => m.Meeting.Id == model.Id).FirstOrDefault();

            if (releasability == null)
            {
                GetRepository<AgendaReleasability>().Save(
                    new AgendaReleasability
                    {
                        Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == model.Id),
                        Releasability =
                            GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == model.ReleasabilityId)
                    });
            }
            else
            {
                releasability.Releasability =
                    GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == model.ReleasabilityId);
                GetRepository<AgendaReleasability>().Save(releasability);
            }
        }

        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id")]
        public ActionResult Manage(int id)
        {
            var meetingViewModel = new AgendaViewModel();
            meetingViewModel.MeetingId = id;
            meetingViewModel.ReportId = GetReportIdFromMeetingId(id);
            meetingViewModel.IsAgendaClosedAndAgreed = HasAgendaBeenAgreed(id);
            meetingViewModel.Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == id);
            if (meetingViewModel.Meeting.Status == MeetingStatus.Planned ||
                meetingViewModel.Meeting.Status == MeetingStatus.Closed)
            {
                meetingViewModel.Closed = true;
            }

            return View("ManageMeeting", meetingViewModel);
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected override ActionResult PrepareNewView(MeetingViewModel model)
        {
            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());

            model.AvailableHosts = BuildAvailableHostsSelectList();
            model.Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList();
            model.OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice();

            var view = View("New", model);
            return view;
        }

        /// <summary>
        /// Creates a select list of available hosts
        /// </summary>
        /// <returns>Select list</returns>
        private SelectList BuildAvailableHostsSelectList()
        {
            return new SelectList(GetRepository<DocumentOwner>().Get(), "Id", "Name");
        }

        /// <summary>
        /// Gets a Meeting Id based on a Report Id.
        /// </summary>
        private int GetReportIdFromMeetingId(int meetingId)
        {
            var returnable = default(int);
            returnable = GetRepository<Report>()
                .Get(rr => rr.MeetingId == meetingId)
                .Select(rr => rr.Id)
                .FirstOrDefault();
            return returnable;
        }

        /// <summary>
        /// Returns the value of the Agenda IsClosed property.
        /// </summary>
        private bool HasAgendaBeenAgreed(int meetingId)
        {
            return GetRepository<Agenda>()
                .Get(a => a.MeetingId == meetingId)
                .Select(a => a.IsClosed)
                .FirstOrDefault();
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(MeetingViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(MeetingViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        protected override ActionResult PrepareDeleteView(MeetingViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(MeetingViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Builds a <see cref="VotingPeriodViewModel"/> from a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <returns>The populated <see cref="VotingPeriodViewModel"/>.</returns>
        private VotingPeriodViewModel BuildVotingPeriodViewModelFromMeeting(Meeting meeting)
        {
            return new VotingPeriodViewModel
            {
                MeetingId = meeting.Id,
                MeetingNumber = meeting.Number,
                MeetingStartDate = meeting.Start,
                MeetingEndDate = meeting.End,
                VotingPeriodStartDate = DateTime.UtcNow.Date
            };
        }
    }
}
