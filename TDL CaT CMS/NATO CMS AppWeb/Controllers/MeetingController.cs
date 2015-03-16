using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.Common;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for meeting views
    /// </summary>
    public class MeetingController : StandardMvcControllerBase<IMeetingRepository,MeetingViewModel,Meeting,int>
    {

        /// <summary>
        /// Group Repository
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public MeetingController(RepositoryFacade repositoryFacade):base(repositoryFacade.MeetingRepository)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Returns meetings for specified group
        /// </summary>
        /// <param name="id">Id of the group to manage meetings for</param>
        /// <returns>Index view </returns>
        [RequireUserInGroupWithRole("id", Account.Roles.Manager)]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var group = _repositoryFacade.GroupRepository.Get(id);

                var currentMeeting = _repositoryFacade.MeetingRepository.GetCurrentMeetingForGroup(group);

                var viewModel = new MeetingIndexViewModel {GroupId = @group.Id, GroupName = @group.Name};
                view = View("Index", viewModel);

                var meetingsForGroup = _repositoryFacade.MeetingRepository.Get(group);
                var viewMeetingViewModels = meetingsForGroup.Select(ConvertToViewModel);
                viewModel.Meetings = ProcessMeetingStates(currentMeeting, viewMeetingViewModels);
            }
            catch(EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        public IEnumerable<MeetingViewModel> ProcessMeetingStates(Meeting currentMeeting, IEnumerable<MeetingViewModel> meetings)
        {
            var processedMeetingViewModels = new List<MeetingViewModel>();
            var agendas = _repositoryFacade.AgendaRepository.Get();
            var anyReportsExistForMeeting = _repositoryFacade.AgendaRepository.Get();

            foreach (var meeting in meetings)
            {
                var existingReport = anyReportsExistForMeeting.Select(a => a.MeetingId == meeting.Id);
                if (existingReport.Contains(true))
                {
                    meeting.HasExistingReports = true;
                }
                if (currentMeeting!=null && meeting.Id == currentMeeting.Id)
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
            var viewModel = new MeetingViewModel
            {
                Id= meeting.Id,
                Number = meeting.Number,
                HostId = meeting.HostId,
                HostName = meeting.Host.Name,
                Start = meeting.Start,
                End= meeting.End,
                GroupId = meeting.Group.Id,
                Location = meeting.Location
            };

            return viewModel;

        }

        /// <summary>
        /// Returns a view for creating new meetings
        /// </summary>
        /// <returns></returns>
        [RequireUserInGroupWithRole("id", Account.Roles.Manager)]
        [HttpGet]
        [GroupSideBar("id")]
        public ActionResult New(int id)
        {
            var suggestedNumber = GetSuggestedNextMeetingNumber(id);
            var model = new MeetingViewModel { Number=suggestedNumber, GroupId = id, Start = DateTime.Now, End = DateTime.Now };     
            var view = PrepareNewView(model);            
            return view;
        }

        /// <summary>
        /// Ovveride the New method so we can use attributes on it.
        /// </summary>
        /// <param name="model">The view model to pass to the base New method.</param>
        /// <returns>Result of inherited classes New method.</returns>
        [RequireUserInGroupWithRole("id", Account.Roles.Manager)]
        [HttpPost]
        [GroupSideBar("id")]
        public override ActionResult New(MeetingViewModel model)
        {
            return base.New(model);
        }

        /// <summary>
        /// Suggests the next meeting number based on the number of the latest scheduled meeting
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private int GetSuggestedNextMeetingNumber(int groupId)
        {
            int suggestedNumber = 1;
            var group = _repositoryFacade.GroupRepository.Get(groupId);
            var meetingsForGroup = _repositoryFacade.MeetingRepository.Get(group);
            var latestScheduledMeeting = meetingsForGroup.OrderByDescending(m=>m.End).FirstOrDefault();

            if(latestScheduledMeeting != null && !(latestScheduledMeeting.Equals(default(Meeting))))
                suggestedNumber = latestScheduledMeeting.Number+1;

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
            var group = _repositoryFacade.GroupRepository.Get(model.GroupId);
            var newMeeting = new Meeting(model.Number, model.Start, model.End, group,model.Id)
            {
                Host = model.HostId !=null? _repositoryFacade.DocumentOwnerRepository.Get(model.HostId.Value):null,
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
        [RequireUserInGroupWithRoleFromMeetingAttribute("id", Account.Roles.Manager)]
        [GroupSideBar("id", GroupSource.MeetingId)]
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
        [RequireUserInGroupWithRoleFromMeetingAttribute("id", Account.Roles.Manager)]
        [GroupSideBar("id", GroupSource.MeetingId)]
        public override ActionResult Update(MeetingViewModel model)
        {
            ActionResult view;

            if(ModelState.IsValid)
            {
                try
                {
                    var meetingToUpdate = _repositoryFacade.MeetingRepository.Get(model.Id);
                    meetingToUpdate.ChangesDates(model.Start, model.End);
                    meetingToUpdate.Host = model.HostId!=null?_repositoryFacade.DocumentOwnerRepository.Get(model.HostId.Value):null;
                    meetingToUpdate.Location = model.Location;
                    meetingToUpdate.Number = model.Number;

                    _repositoryFacade.MeetingRepository.Save(meetingToUpdate);
                    view = PrepareUpdateActionSuccessRedirect(model);
                }
                catch(Exception ex)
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

        [RequireUserInGroupWithRoleFromMeetingAttribute("id", Account.Roles.Manager)]
        [GroupSideBar("id", GroupSource.MeetingId)]
        public ActionResult Manage(int id)
        {
            var meetingViewModel = new AgendaViewModel();
            meetingViewModel.MeetingId = id;
            meetingViewModel.ReportId = GetReportIdFromMeetingId(id);
            meetingViewModel.IsAgendaClosedAndAgreed = HasAgendaBeenAgreed(id);

            return View("ManageMeeting", meetingViewModel);
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected override ActionResult PrepareNewView(MeetingViewModel model)
        {
            var view = View("New", model);
            model.AvailableHosts = BuildAvailableHostsSelectList();
            return view;
        }

        /// <summary>
        /// Creates a select list of available hosts
        /// </summary>
        /// <returns>Select list</returns>
        private SelectList BuildAvailableHostsSelectList()
        {
            return new SelectList(_repositoryFacade.DocumentOwnerRepository.Get(), "Id", "Name");
        }


        /// <summary>
        /// Gets a Meeting Id based on a Report Id.
        /// </summary>
        private int GetReportIdFromMeetingId(int meetingId)
        {
            var returnable = default(int);
            returnable = _repositoryFacade.ReportRepository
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
            return _repositoryFacade.AgendaRepository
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
            return RedirectToAction("Index", new {id = model.GroupId});
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(MeetingViewModel model)
        {
            return RedirectToAction("Index", new {id = model.GroupId});        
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