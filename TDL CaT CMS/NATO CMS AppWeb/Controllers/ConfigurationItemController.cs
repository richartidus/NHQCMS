using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for configuration items
    /// </summary>
    public class ConfigurationItemController : Controller
    {

        /// <summary>
        /// Repository of the group
        /// </summary>
        private IGroupRepository m_repository = default(IGroupRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repository">Group repository this group will use</param>
        public ConfigurationItemController(IGroupRepository repository)
        {
            this.m_repository = repository;
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied
        /// </summary>
        /// <returns></returns>
        /// <param name="groupId">Id of the group to show configuration items for</param>
        public ActionResult Index(int groupId)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var group = m_repository.Get(groupId);
                ViewBag.GroupName = group.Name;
                ViewBag.GroupId = group.Id;
                var configurationItems = group.ConfigurationItems.Select(cItem => ConvertToViewModel(cItem));
                view = View("Index", configurationItems);
            }
            catch(EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        /// <summary>
        /// Returns a view for creating a new action time
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult New(int groupId)
        {
            var viewModel = new ConfigurationItemViewModel() { GroupId = groupId };
            return View("New", viewModel);
        }

        /// <summary>
        /// Converts the configuration item domain model into the view model
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private ConfigurationItemViewModel ConvertToViewModel(ConfigurationItem item)
        {
            var viewModel = new ConfigurationItemViewModel()
            {
                Id = item.Id,
                Name = item.Name,
                Abbreviation = item.Abbreviation,
                GroupId = item.Group.Id,
            };
            return viewModel;
        }

    }
}