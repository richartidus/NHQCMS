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
    public class MeetingController : Controller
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

            }
            catch(EntityNotFoundException)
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
        public ActionResult New(int id)
        {
            var model = new MeetingViewModel() { GroupId = id, Start = DateTime.Now, End = DateTime.Now };
            var view = CreateNewView(model);            
            return view;
        }

        /// <summary>
        /// Creates a new meeting in the database
        /// </summary>
        /// <param name="model">Meeting details to create</param>
        /// <returns>View depending on result of create operation</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(MeetingViewModel model)
        {
            ActionResult view = default(ActionResult);

            if (ModelState.IsValid)
            {
                model.Start = model.Start.ChangeKindToUTC();
                model.End = model.End.ChangeKindToUTC();
                var group = m_GroupRepository.Get(model.GroupId);
                var meetingFactory = new MeetingFactory(m_MeetingRepository.Get(group));
                var newMeeting = meetingFactory.Create(model.Number, model.Start, model.End, group);

                newMeeting.Host = m_NationRepository.Get(model.HostId);
                newMeeting.Location = model.Location;

                try
                {
                    m_MeetingRepository.Save(newMeeting);
                    view = RedirectToAction("Index", new { id = model.GroupId });
                }
                catch (Exception ex)
                {
                    view = CreateNewView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = CreateNewView(model);
            }
            
            return view;
        }

        /// <summary>
        /// Creates the new view
        /// </summary>
        /// <param name="model">Model to add to view</param>
        /// <returns></returns>
        private ActionResult CreateNewView(MeetingViewModel model)
        {
            var view = View("New", model);
            model.AvailableHosts = new SelectList(m_NationRepository.Get(), "Id", "Name");
            return view;
        }


	}
}