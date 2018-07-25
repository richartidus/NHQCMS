using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for meeting views
    /// </summary>
    public class MeetingController : StandardMvcControllerBase<MeetingViewModel, Meeting>
    {
        private readonly MeetingModelConverter m_meetingModelConverter;

        /// <summary>
        /// Helper to use when resolving <see cref="Releasability"/>'s and originators choice.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging errors and actions.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="Releasability"/> editor.</param>
        /// <param name="meetingService">Service for interacting with <see cref="Meeting"/> entities.</param>
        /// <param name="classificationService">Service for interacting with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interacting with <see cref="Releasability"/> entities.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        public MeetingController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            IMeetingService meetingService,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(logger, unitOfWork)
        {
            m_meetingModelConverter = new MeetingModelConverter();
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService));
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService));
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService));
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder));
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
            }

            return returnValue;
        }

        /// <summary>
        /// Overrides the base Update method so we can use attributes on it.
        /// </summary>
        /// <param name="id">ID of the meeting to update.</param>
        /// <returns>Base classes Update method result.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// If the meeting meets the criteria for being opened <see cref="ShouldMeetingBeOpened(int)"/>
        /// then the view for setting the end date for that meetings Voting Period is returned to the user.
        /// </summary>
        /// <param name="id">The Id of the meeting to be opened.</param>
        /// <returns>View for editing that meetings Voting Period.</returns>
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.MeetingId)]
        [HttpGet]
        public ActionResult CreateVotingPeriodForMeeting(int id)
        {
            var returnValue = default(ActionResult);

            // Fetch the meeting.
            var meeting = GetRepository<Meeting>().Get(id);

            // Check whether the meeting can be opened.
            if (meeting.CanManuallyOpen)
            {
                // Generate the default voting period dates for the meeting.
                var votingDateHelper = new MeetingDatesHelper(meeting);
                var meetingDates = votingDateHelper.GetDefaultDates();

                // Populate the view model for the voting period.
                var votingPeriodViewModel = new VotingPeriodViewModel(meeting);
                votingPeriodViewModel.VotingAssociationEndDate = meetingDates.VotingAssociationEndDate;
                votingPeriodViewModel.VotingPeriodEndDate = meetingDates.VotingPeriodEndDate;

                // Provide the user the option to customise the voting period dates.
                returnValue = View("CreateVotingPeriodForMeeting", votingPeriodViewModel);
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
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", ResolverIdSource.MeetingId)]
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
                if (meeting.CanManuallyOpen)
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
                var votingPeriodViewModel = new VotingPeriodViewModel(meeting);
                votingPeriodViewModel.VotingAssociationEndDate = viewModel.VotingAssociationEndDate;
                votingPeriodViewModel.VotingPeriodEndDate = viewModel.VotingPeriodEndDate;

                // Return to the voting period creation screen to show the errors.
                returnValue = View("CreateVotingPeriodForMeeting", votingPeriodViewModel);
            }

            return returnValue;
        }

        /// <summary>
        /// Updates the meeting in the database
        /// </summary>
        /// <param name="model">Model to update meeting with</param>
        /// <returns>Appropriate view depending on result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "Id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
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
                    var classification = _classificationService.Get(model.Classification.ClassificationId.Value);

                    var meeting = new Meeting(
                        meetingToUpdate.Number,
                        model.Start,
                        model.End,
                        meetingToUpdate.Group,
                        meetingToUpdate.Id)
                    {
                        Status = model.MeetingState,
                        Classification = classification
                    };

                    var meetingDatesHelper = new MeetingDatesHelper(meeting);
                    var meetingDates = meetingDatesHelper.GetDefaultDates();

                    // if the meeting end date has been changed, then the voting association
                    // and the voting period end dates need to be changed to their defaults.
                    if (model.Start.Date != meetingToUpdate.Start.Date)
                    {
                        ResetVotableDocumentsEndDates(model, meetingDates);
                        if (meetingToUpdate.Status == MeetingStatus.Open)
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
                    if (model.Releasability.ReleasabilityId == null)
                    {
                        meetingToUpdate.Releasability = _releasabilityService.GetNoneReleasability();
                    }
                    else
                    {
                        meetingToUpdate.Releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                        model.Releasability.ReleasabilityId.Value, model.Releasability.OriginatorsChoiceMembers);
                    }

                    meetingToUpdate.Classification = classification;

                    GetRepository<Meeting>().Save(meetingToUpdate);
                    if (meetingToUpdate.Status == MeetingStatus.Planned)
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
        /// If a Meeting exists, then this is the action that is used to edit the voting dates.
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [GroupSideBar("GroupId")]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "MeetingId", ResolverIdSource.MeetingId)]
        public ActionResult EditVotingPeriod(VotingPeriodViewModel viewModel)
        {
            ActionResult view = default(RedirectToRouteResult);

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
            catch (ModelInvalidException exception)
            {
                viewModel.MeetingNumber = meeting.Number;
                viewModel.MeetingStartDate = meeting.Start;
                viewModel.MeetingEndDate = meeting.End;
                view = View("ChangeVotingDates", viewModel);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return view;
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected override ActionResult PrepareNewView(MeetingViewModel model)
        {
            model.AvailableHosts = BuildAvailableHostsSelectList();
            model.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .Build();
            model.Classification = _classificationEditorModelBuilder
                .Build();

            var view = View("New", model);
            return view;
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
        /// Converts the model into an entity
        /// </summary>
        /// <param name="model">Model to convert</param>
        /// <returns>converted entity</returns>
        protected override Meeting ConvertToDomainModel(MeetingViewModel model)
        {
            model.Start = model.Start.ChangeKindToUTC();
            model.End = model.End.ChangeKindToUTC();
            var group = GetRepository<Group>().Get(model.GroupId);
            var releasability = default(Releasability);

            if (model.Releasability.ReleasabilityId == null)
            {
                releasability = GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Where(x => x.Name == Releasability.NoneName)
                    .SingleOrDefault();
            }
            else
            {
                releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                model.Releasability.ReleasabilityId.Value,
                model.Releasability.OriginatorsChoiceMembers);
            }

            var classification = _classificationService.Get(model.Classification.ClassificationId.Value);

            var newMeeting = new Meeting(model.Number, model.Start, model.End, group, model.Id)
            {
                Host = model.HostId != null ? GetRepository<DocumentOwner>().Get(model.HostId.Value) : null,
                Location = model.Location,
                Status = model.MeetingState,
                Releasability = releasability,
                Classification = classification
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
            var meeting = UnitOfWork.GetRepository<Meeting>().Get(model.Id);

            model.AvailableHosts = BuildAvailableHostsSelectList();
            if (model.Releasability == null || model.Releasability.ReleasabilityId == null)
            {
                model.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .Build();
            }
            else
            {
                model.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(meeting.Releasability)
                .Build();
            }

            model.Classification = _classificationEditorModelBuilder
                .Build();
            model.Classification.ClassificationId = meeting.Classification.Id;
            model.AvailableHosts = BuildAvailableHostsSelectList();

            var view = View("Update", model);
            return view;
        }

        /// <summary>
        /// Conversion from meeting entity to view model.
        /// </summary>
        /// <returns>Meeting view model</returns>
        protected override MeetingViewModel ConvertToViewModel(Meeting meeting)
        {
            return m_meetingModelConverter.ConvertToViewModel(meeting);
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

        private MeetingViewModel GenerateNewMeetingModel(int id)
        {
            var suggestedNumber = GetSuggestedNextMeetingNumber(id);

            var model = new MeetingViewModel
            {
                Number = suggestedNumber,
                GroupId = id,
                Start = DateTime.UtcNow,
                End = DateTime.UtcNow.AddDays(1),
                Releasability = _releasabilityEditorModelBuilder
                    .SetEditorUser(GetCurrentUser())
                    .Build()
            };
            return model;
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
        /// Edit an open Meeting's Voting Period.
        /// </summary>
        private ActionResult ChangeVotingDates(MeetingViewModel viewModel)
        {
            var votingPeriod = GetRepository<VotingPeriod>().Get(vp => vp.Meeting.Id == viewModel.Id).FirstOrDefault();

            var model = new VotingPeriodViewModel(votingPeriod);

            return View("ChangeVotingDates", model);
        }

        /// <summary>
        /// Only get the documents that have not had their voting end date changed from the default
        /// and update these to reflect the new default date as set by the
        /// </summary>
        private void ResetVotableDocumentsEndDates(MeetingViewModel model, MeetingDatesViewModel meetingDates)
        {
            var votingPeriod = GetVotingPeriodForMeeting(model);
            var votingDocumentLink = GetRepository<RevisionVotingPeriodLink>()
                .Get(dvl => dvl.Revision.Meeting.Id == model.Id)
                .Where(dvl => dvl.End.Date == votingPeriod.PeriodEnd.Date);
            foreach (var documentLink in votingDocumentLink)
            {
                documentLink.End = meetingDates.VotingPeriodEndDate;
                GetRepository<RevisionVotingPeriodLink>().Save(documentLink);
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

        /// <summary>
        /// Creates a select list of available hosts
        /// </summary>
        /// <returns>Select list</returns>
        private SelectList BuildAvailableHostsSelectList()
        {
            return new SelectList(GetRepository<DocumentOwner>().Get(), "Id", "Name");
        }
    }
}
