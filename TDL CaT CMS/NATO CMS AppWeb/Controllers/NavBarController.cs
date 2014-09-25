using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the nav bar
    /// </summary>
    public class NavBarController : Controller
    {

        /// <summary>
        /// Repository for groups
        /// </summary>
        private IGroupRepository m_GroupRepository = default(IGroupRepository);
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="groupRepository">Group repository</param>
        public NavBarController(IGroupRepository groupRepository)
        {
            m_GroupRepository = groupRepository;
        }

        /// <summary>
        /// Returns the navbar
        /// </summary>
        /// <returns>Navbar as partial view</returns>
        public PartialViewResult NavBar()
        {
            var groups = m_GroupRepository.Get();

            var navBarModel = new NavBarModel();
          
            navBarModel.Groups = groups.Select(group => new NavBarGroupModel() { Id = group.Id, Name = group.Name });
            
            return PartialView("_NavBar",navBarModel);
        }
	}
}