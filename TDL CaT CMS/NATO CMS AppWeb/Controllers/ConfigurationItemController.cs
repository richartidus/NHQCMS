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
        /// Group Repository
        /// </summary>
        private IGroupRepository m_GroupRepository = default(IGroupRepository);

        /// <summary>
        /// Nation repository
        /// </summary>
        private INationRepository m_NationRepository = default(INationRepository);

        /// <summary>
        /// Configuration item respository
        /// </summary>
        private IConfigurationItemRepository m_ConfigurationItemRepository = default(IConfigurationItemRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="groupRepository">Group repository this group will use</param>
        public ConfigurationItemController(IConfigurationItemRepository configurationItemRepository, IGroupRepository groupRepository, INationRepository nationRepository)
        {
            this.m_ConfigurationItemRepository = configurationItemRepository;
            this.m_GroupRepository = groupRepository;
            this.m_NationRepository = nationRepository;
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
                var group = m_GroupRepository.Get(groupId);
                ViewBag.GroupName = group.Name;
                ViewBag.GroupId = group.Id;
                var configurationItems = group.ConfigurationItems.Select(cItem => ConvertToViewModel(cItem));
                view = View("Index", configurationItems);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        /// <summary>
        /// Returns a view for creating a new configuration item
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult New(int groupId)
        {
            var viewModel = new ConfigurationItemViewModel() { GroupId = groupId };
            AddAvailableCustodiansToViewBag();
            return View("New", viewModel);
        }

        /// <summary>
        /// Adds the supplied model to the database
        /// </summary>
        /// <param name="model">view model to create configuration item from</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]ConfigurationItemViewModel model)
        {
            ActionResult view = View("New", model);

            if (ModelState.IsValid)
            {
                try
                {
                    var configurationItem = ConvertToDomainModel(model);
                    m_ConfigurationItemRepository.Save(configurationItem);
                    view = RedirectToAction("Index", new { groupId = configurationItem.Group.Id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    AddAvailableCustodiansToViewBag();
                }
            }
            else
            {
                AddAvailableCustodiansToViewBag();
            }

            return view;
        }


        /// <summary>
        /// Returns a view to update a configuration item with
        /// </summary>
        /// <param name="groupId">Id of the group this belongs this</param>
        /// <param name="id">Configuration item id</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view = default(ActionResult);
            AddAvailableCustodiansToViewBag();
            try
            {
                var configurationItem = m_ConfigurationItemRepository.Get(id);
                var viewModel = ConvertToViewModel(configurationItem);
                view = View("Update", viewModel);

            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates the supplied configuration item in the database
        /// </summary>
        /// <param name="model">Model to update</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ConfigurationItemViewModel model)
        {
            ActionResult view = View("Update", model);

            if (ModelState.IsValid)
            {
                var configurationItem = ConvertToDomainModel(model);
                try
                {
                    m_ConfigurationItemRepository.Save(configurationItem);
                    view = RedirectToAction("Index", new { groupId = model.GroupId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    AddAvailableCustodiansToViewBag();
                }
            }
            else
            {
                AddAvailableCustodiansToViewBag();
            }

            return view;
        }


        /// <summary>
        /// Adds custodians to the view bag
        /// </summary>
        private void AddAvailableCustodiansToViewBag()
        {
            var custodians = m_NationRepository.Get().OrderBy(nation => nation.Abbreviation);
            ViewBag.Custodians = custodians;
        }

        /// <summary>
        /// Converts a view model into a domain model
        /// </summary>
        /// <param name="model">Model to convert</param>
        /// <returns>Converted Model</returns>
        private ConfigurationItem ConvertToDomainModel(ConfigurationItemViewModel model)
        {
            var custodian = m_NationRepository.Get(model.CustodianId);
            var domainModel = new ConfigurationItem(model.Id, model.Name, model.Abbreviation, custodian);
            domainModel.SetGroup(m_GroupRepository.Get(model.GroupId));
            return domainModel;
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
                CustodianId = item.Custodian.Id,
                GroupId = item.Group.Id,
                CustodianName = item.Custodian.Name
            };
            return viewModel;
        }

    }
}