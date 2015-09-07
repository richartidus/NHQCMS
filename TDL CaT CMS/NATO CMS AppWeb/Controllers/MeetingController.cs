using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.Common;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;
using System.Collections.Generic;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Releasabilities;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for meeting views
    /// </summary>
    public class MeetingController : StandardMvcControllerBase<MeetingViewModel, Meeting>
    {
        private readonly MeetingModelConverter m_meetingModelConverter;

        public MeetingController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_meetingModelConverter = new MeetingModelConverter();
        }

        /// <summary>
        /// Returns meetings for specified group
        /// </summary>
        /// <param name="id">Id of the group to manage meetings for</param>
        /// <returns>Index view </returns>
        [RequireUserInGroup("id", GroupIdSource.GroupId, Account.Roles.Manager)]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var group = GetRepository<Group>().Get(id);

                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

                var viewModel = new MeetingIndexViewModel { GroupId = @group.Id, GroupName = @group.Name };
                view = View("Index", viewModel);

                var meetingsForGroup = GetRepository<Meeting>().Get(group);
                var viewMeetingViewModels = meetingsForGroup.Select(ConvertToViewModel);
                viewModel.Meetings = ProcessMeetingStates(currentMeeting, viewMeetingViewModels);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        public IEnumerable<MeetingViewModel> ProcessMeetingStates(Meeting currentMeeting, IEnumerable<MeetingViewModel> meetings)
        {
            var processedMeetingViewModels = new List<MeetingViewModel>();

            var anyReportsExistForMeeting = GetRepository<Agenda>().Get();

            foreach (var meeting in meetings)
            {
                var existingReport = anyReportsExistForMeeting.Select(a => a.MeetingId == meeting.Id);
                if (existingReport.Contains(true))
                {
                    meeting.HasExistingReports = true;
                }
                if (currentMeeting != null && meeting.Id == currentMeeting.Id)
                {
                    meeting.MeetingState = MeetingStatus.Open;
                }
                else if (meeting.End < DateTime.UtcNow)
                {
                    meeting.MeetingState = MeetingStatus.Closed;
                }
                else if (meeting.End > DateTime.Now)
                {
                    meeting.MeetingState = MeetingStatus.Planned;
                }

                processedMeetingViewModels.Add(meeting);
            }
            return processedMeetingViewModels;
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
        /// Returns a view for creating new meetings
        /// </summary>
        /// <returns></returns>
        [RequireUserInGroup("id", GroupIdSource.GroupId, Account.Roles.Manager)]
        [HttpGet]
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
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());

            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };

            var model = new MeetingViewModel
            {
                Number = suggestedNumber,
                GroupId = id,
                Start = DateTime.Now,
                End = DateTime.Now,
                Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList(),
                OriginatorsChoice = originatorsChoiceViewModelModal,
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice()
            };
            return model;
        }

        /// <summary>
        /// Override the New method so we can use attributes on it.
        /// Saves a meeting, then uses that meeting to set the Releasability.
        /// </summary>
        /// <param name="model">The view model to pass to the base New method.</param>
        /// <returns>Result of inherited classes New method.</returns>
        [RequireUserInGroup("id", GroupIdSource.GroupId, Account.Roles.Manager)]
        [HttpPost]
        [GroupSideBar("id")]
        public override ActionResult New(MeetingViewModel model)
        {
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

            if (latestScheduledMeeting != null && !(latestScheduledMeeting.Equals(default(Meeting))))
                suggestedNumber = latestScheduledMeeting.Number + 1;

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
                Location = model.Location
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
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());

            model.AvailableHosts = BuildAvailableHostsSelectList();
            model.Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList();
            model.OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice();

            var releasability = GetRepository<AgendaReleasability>().Get(r => r.Meeting.Id == model.Id).FirstOrDefault().Releasability;
            model.ReleasabilityId = releasability.Id;


            if(releasability.OriginatorsChoice)
            {
                var releasabilities = model.Releasabilities.ToList();
                releasabilities.Insert(0, new SelectListItem() { Value = model.ReleasabilityId.ToString(), Text = releasability.DisplayName, Selected = true });
                model.Releasabilities = new SelectList(releasabilities, "Value", "Text");
            }
                                
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };

            var originatorsChoice = GetRepository<AgendaReleasability>().Get(a => a.Meeting.Id == model.Id).FirstOrDefault();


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
        [RequireUserInGroup("id", GroupIdSource.MeetingId, Account.Roles.Manager)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// Updates the meeting in the database
        /// </summary>
        /// <param name="model">Model to update meeting with</param>
        /// <returns>Appropriate view depending on result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup("id", GroupIdSource.MeetingId, Account.Roles.Manager)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        public override ActionResult Update(MeetingViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var meetingToUpdate = GetRepository<Meeting>().Get(model.Id);
                    meetingToUpdate.ChangesDates(model.Start, model.End);
                    meetingToUpdate.Host = model.HostId != null ? GetRepository<DocumentOwner>().Get(model.HostId.Value) : null;
                    meetingToUpdate.Location = model.Location;
                    meetingToUpdate.Number = model.Number;

                    GetRepository<Meeting>().Save(meetingToUpdate);
                    SaveReleasability(model);
                    view = PrepareUpdateActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    view = PrepareUpdateView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = PrepareUpdateView(model);
            }

            return view;
        }

        private void SaveReleasability(MeetingViewModel model)
        {
            if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
            {
                var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                    GetRepository<Nation>());
                var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                    .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
            }
            else if (model.ReleasabilityId == null)
            {
                model.ReleasabilityId = GetRepository<Releasability>().Get(releasabilty => releasabilty.Name == "None").First().Id;
            }

            var releasability = GetRepository<AgendaReleasability>().Get(m => m.Meeting.Id == model.Id).FirstOrDefault();

            if (releasability == null)
            {
                GetRepository<AgendaReleasability>().Save(new AgendaReleasability
                {
                    Meeting = GetRepository<Meeting>().Get().FirstOrDefault(m => m.Id == model.Id),
                    Releasability = GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == model.ReleasabilityId)
                });
            }
            else
            {
                releasability.Releasability = GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == model.ReleasabilityId);
                GetRepository<AgendaReleasability>().Save(releasability);
            }

        }

        [RequireUserInGroup("id", GroupIdSource.MeetingId, Account.Roles.Manager)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult Manage(int id)
        {
            var meetingViewModel = new AgendaViewModel();
            meetingViewModel.MeetingId = id;
            meetingViewModel.ReportId = GetReportIdFromMeetingId(id);
            meetingViewModel.IsAgendaClosedAndAgreed = HasAgendaBeenAgreed(id);
            meetingViewModel.Meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            if (meetingViewModel.Meeting.End < DateTime.Now)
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
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());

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
    }
}