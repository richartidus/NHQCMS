
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the group entity
    /// </summary>
    public class GroupController : Controller
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        IGroupRepository m_Repository = default(IGroupRepository);
        
        /// <summary>
        /// Group controller constructor
        /// </summary>
        /// <param name="repository">Repository to be used by the controller</param>
        public GroupController(IGroupRepository repository)
        {
            this.m_Repository = repository;
        }

        /// <summary>
        /// Returns the index view for the groups
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var groups = m_Repository.Get()
                .Select(group=>Convert(group));
            return View("Index",groups);
        }

        /// <summary>
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns></returns>
        private GroupViewModel Convert(Group group)
        {
            var viewGroup = new GroupViewModel()
                {
                    Id = group.Id,
                    Name = group.Name,
                    Parent = Convert(group.Parent),
                    Children = group.Children.Select(child=>Convert(child))
                };
            return viewGroup;

        }

	}
}