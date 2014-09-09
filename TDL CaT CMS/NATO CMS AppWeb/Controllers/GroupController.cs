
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
                .Select(group=>ConvertToViewModel(group));
            return View("Index",groups);
        }

        /// <summary>
        /// Returns a view for creating a new Group
        /// </summary>
        /// <returns>Blank view</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New",new GroupViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude ="Id")]GroupViewModel model)
        {
            ActionResult returnResult = View(model);
            
            if(ModelState.IsValid)
            {
                var group = ConvertToDomainModel(model);

                try
                {
                    m_Repository.Save(group);
                    returnResult = RedirectToAction("Index");
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return returnResult;
        }

        /// <summary>
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns></returns>
        private GroupViewModel ConvertToViewModel(Group group)
        {
            GroupViewModel viewGroup = null;
            
            if (group != null)
            {
                    viewGroup = new GroupViewModel()
                    {
                        Id = group.Id,
                        Name = group.Name,
                        Parent = ConvertToViewModel(group.Parent),
                        Children = group.Children.Select(child => ConvertToViewModel(child))
                    };
            }
            return viewGroup;

        }

        /// <summary>
        /// Converts from the group view model to the domain model
        /// </summary>
        /// <param name="viewModel">View model to convert</param>
        /// <returns>Convert domain object</returns>
        private Group ConvertToDomainModel(GroupViewModel viewModel)
        {
            var group = new Group()
            {
              Name = viewModel.Name  
            };
            return group;
        }

	}
}