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
        /// Constructor
        /// </summary>
        /// <param name="groupRepository">Group respository</param>
        public MeetingController(IGroupRepository groupRepository)
        {
            m_GroupRepository = groupRepository;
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
            
            return View("New",model);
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
            ActionResult view = View("New", model);

            if (ModelState.IsValid)
            {
                model.Start = model.Start.ChangeKindToUTC();
                model.End = model.End.ChangeKindToUTC();

                var existingMeetingForGroup = null;

                var factory = new MeetingFactory();


            }
            return view;
        }


	}
}