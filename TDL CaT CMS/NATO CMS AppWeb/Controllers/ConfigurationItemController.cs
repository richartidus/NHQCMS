using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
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
    public class ConfigurationItemController : StandardMvcControllerBase<IConfigurationItemRepository,ConfigurationItemViewModel,ConfigurationItem,int>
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
        /// Constructor
        /// </summary>
        /// <param name="configurationItemRepository">Configuration item repository</param>
        /// <param name="groupRepository">Group repository this group will use</param>
        /// <param name="nationRepository">Nation repository</param>
        public ConfigurationItemController(IConfigurationItemRepository configurationItemRepository, IGroupRepository groupRepository, INationRepository nationRepository):base(configurationItemRepository)
        {       
            this.m_GroupRepository = groupRepository;
            this.m_NationRepository = nationRepository;
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied
        /// </summary>
        /// <returns></returns>
        /// <param name="id">Id of the group to show configuration items for</param>
        public ActionResult Index(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var group = m_GroupRepository.Get(id);
                ViewBag.GroupName = group.Name;
                ViewBag.GroupId = group.Id;
                var configurationItems = group.ConfigurationItems.Select(cItem => ConvertToViewModel(cItem));
                view = View("Index", configurationItems);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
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
        protected override ConfigurationItem ConvertToDomainModel(ConfigurationItemViewModel model)
        {
            var custodian = m_NationRepository.Get(model.CustodianId);
            var domainModel = new ConfigurationItem(model.Id, model.Name, model.Abbreviation, custodian);
            domainModel.SetGroup(m_GroupRepository.Get(model.GroupId));
            return domainModel;
        }

        /// <summary>
        /// Converts the configuration item domain model into the view model
        /// </summary>
        /// <param name="item">Configuration item to convert</param>
        /// <returns></returns>
        protected override ConfigurationItemViewModel ConvertToViewModel(ConfigurationItem item)
        {
            var converter = new ConfigurationItemModelConverter();
            return converter.ToViewModel(item);
        }


        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ConfigurationItemViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        protected override ActionResult PrepareNewView(ConfigurationItemViewModel model)
        {
            AddAvailableCustodiansToViewBag();
            return View(model);
        }

        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ConfigurationItemViewModel model)
        {
            return RedirectToAction("Index", new { id = model.GroupId });
        }

        protected override ActionResult PrepareUpdateView(ConfigurationItemViewModel model)
        {
            AddAvailableCustodiansToViewBag();
            return View(model);
        }
    }
}