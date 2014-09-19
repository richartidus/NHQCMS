using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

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
        /// 
        /// </summary>
        /// <param name="groupRepository"></param>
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

        public ActionResult New()
        {
            return View("New");
        }

	}
}