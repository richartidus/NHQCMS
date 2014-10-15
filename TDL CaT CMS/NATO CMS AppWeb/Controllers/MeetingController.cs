using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Common;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for meeting views
    /// </summary>
    public class MeetingController : StandardMvcControllerBase
    {

        /// <summary>
        /// Group Repository
        /// </summary>
        private IGroupRepository m_GroupRepository = default(IGroupRepository);

        /// <summary>
        /// Repository for nations
        /// </summary>
        private INationRepository m_NationRepository = default(INationRepository);

        /// <summary>
        /// Repository meeting
        /// </summary>
        private IMeetingRepository m_MeetingRepository = default(IMeetingRepository);


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="groupRepository">Group respository</param>
        /// <param name="nationRepository">Repository of nations</param>
        public MeetingController(IMeetingRepository meetingRepository,INationRepository nationRepository, IGroupRepository groupRepository)
        {
            m_GroupRepository = groupRepository;
            m_NationRepository = nationRepository;
            m_MeetingRepository = meetingRepository;
        }

        /// <summary>
        /// Returns meetings for specified group
        /// </summary>
        /// <param name="id">Id of the group to manage meetings for</param>
        /// <returns>Index view </returns>
        public ActionResult Index(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var group = m_GroupRepository.Get(id);

                var viewModel = new MeetingIndexViewModel();
                viewModel.GroupId = group.Id;
                viewModel.GroupName = group.Name;
                view = View("Index", viewModel);

                var meetingsForGroup = m_MeetingRepository.Get(group);
                var viewMeetingViewModels = meetingsForGroup.Select(meeting => ConvertToViewModel(meeting));
                viewModel.Meetings = viewMeetingViewModels;
            }
            catch(EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        /// <summary>
        /// Conversion from meeting entity to view model.
        /// </summary>
        /// <returns>Meeting view model</returns>
        private MeetingViewModel ConvertToViewModel(Meeting meeting)
        {
            var viewModel = new MeetingViewModel()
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
        [HttpGet]
        public ActionResult New(int id)
        {
            
            var suggestedNumber = GetSuggestedNextMeetingNumber(id);
            var model = new MeetingViewModel() { Number=suggestedNumber, GroupId = id, Start = DateTime.Now, End = DateTime.Now };     
            var view = PrepareNewView(model);            
            return view;
        }

        /// <summary>
        /// Suggests the next meeting number based on the number of the latest scheduled meeting
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private int GetSuggestedNextMeetingNumber(int groupId)
        {
            int suggestedNumber = 1;
            var group = m_GroupRepository.Get(groupId);
            var meetingsForGroup = m_MeetingRepository.Get(group);
            var latestScheduledMeeting = meetingsForGroup.OrderByDescending(m=>m.End).FirstOrDefault();

            if(latestScheduledMeeting!=default(Meeting))
                suggestedNumber = latestScheduledMeeting.Number+1;

            return suggestedNumber;

        }

        /// <summary>
        /// Creates a new meeting in the database
        /// </summary>
        /// <param name="model">Meeting details to create</param>
        /// <returns>View depending on result of create operation</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude="Id")]MeetingViewModel model)
        {
            ActionResult view = default(ActionResult);

            if (ModelState.IsValid)
            {
                var newMeeting = ConvertToEntity(model);

                try
                {
                    m_MeetingRepository.Save(newMeeting);
                    view = RedirectToAction("Index", new { id = model.GroupId });
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = PrepareNewView(model);
            }
            
            return view;
        }

        /// <summary>
        /// Converts the model into an entity
        /// </summary>
        /// <param name="model">Model to convert</param>
        /// <returns>converted entity</returns>
        private Meeting ConvertToEntity(MeetingViewModel model)
        {
            model.Start = model.Start.ChangeKindToUTC();
            model.End = model.End.ChangeKindToUTC();
            var group = m_GroupRepository.Get(model.GroupId);
            var newMeeting = new Meeting(model.Number, model.Start, model.End, group,model.Id);
            newMeeting.Host = m_NationRepository.Get(model.HostId);
            newMeeting.Location = model.Location;
            return newMeeting;
        }

        /// <summary>
        /// Returns a view for editing the meeting matching the supplied id
        /// </summary>
        /// <param name="id">Id of the meeting to update</param>
        /// <returns>Update view</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view = default(ActionResult);
            try
            {
                var meeting = m_MeetingRepository.Get(id);
                var meetingViewModel = ConvertToViewModel(meeting);       
                view = PrepareUpdateView(meetingViewModel);
            }
            catch(EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Prepares the update view for the update actions
        /// </summary>
        /// <param name="model">Model to attached to view</param>
        /// <returns>Prepared update view</returns>
        private ActionResult PrepareUpdateView(MeetingViewModel model)
        {
            model.AvailableHosts = BuildAvailableHostsSelectList();
            var view = View("Update", model);
            return view;
        }

        /// <summary>
        /// Updates the meeting in the database
        /// </summary>
        /// <param name="model">Model to update meeting with</param>
        /// <returns>Appropriate view depending on result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(MeetingViewModel model)
        {
            ActionResult view = default(ActionResult);

            if(ModelState.IsValid)
            {
                var meetingToUpdate = m_MeetingRepository.Get(model.Id);

                meetingToUpdate.ChangesDates(model.Start,model.End);
                meetingToUpdate.Host= m_NationRepository.Get(model.HostId);
                meetingToUpdate.Location= model.Location;
                meetingToUpdate.Number= model.Number;

                try
                {
                    m_MeetingRepository.Save(meetingToUpdate);
                    view = RedirectToAction("Index", new { id = model.GroupId });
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


        /// <summary>
        /// Creates the new view
        /// </summary>
        /// <param name="model">Model to add to view</param>
        /// <returns></returns>
        private ActionResult PrepareNewView(MeetingViewModel model)
        {
            var view = View("New", model);
            model.AvailableHosts = BuildAvailableHostsSelectList();
            return view;
        }

        /// <summary>
        /// Creates a select list of available nations
        /// </summary>
        /// <returns>Select list</returns>
        private SelectList BuildAvailableHostsSelectList()
        {
            return new SelectList(m_NationRepository.Get(), "Id", "Name");
        }

	}
}