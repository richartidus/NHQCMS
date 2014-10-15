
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
    /// Controller for the configuration item edition views
    /// </summary>
    public class ConfigurationItemEditionController : StandardMvcControllerBase<IConfigurationItemEditionRepository,ConfigurationItemEditionViewModel,ConfigurationItemEdition,int>
    {
        /// <summary>
        /// Repository used by the controller for configuration items
        /// </summary>
        private IConfigurationItemRepository m_ConfigurationItemRepository = default(IConfigurationItemRepository);

        /// <summary>
        /// Constructor 
        /// </summary>
        /// <param name="configurationItemEditionRepository">Repository for configuration item edition</param>
        /// <param name="configurationItemRepository">Repository for configuration items</param>
        public ConfigurationItemEditionController(IConfigurationItemEditionRepository configurationItemEditionRepository, IConfigurationItemRepository configurationItemRepository):base(configurationItemEditionRepository)
        {
            m_ConfigurationItemRepository = configurationItemRepository;
        }

        /// <summary>
        /// Returns view containing all editions for a given configuratin item
        /// </summary>
        /// <param name="id">Id of the configuration item to manage editions for</param>
        /// <returns>View</returns>
        public ActionResult Index(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var configurationItem = m_ConfigurationItemRepository.Get(id);

                var converter = new ConfigurationItemModelConverter();
                var viewModel = converter.ToViewModel(configurationItem);
                view = View("Index", viewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Returns a view for creating a new edition
        /// </summary>
        /// <returns>view for creating new edition</returns>
        /// <param name="id">Id of the configuration item</param>
        [HttpGet]
        public ActionResult New(int id)
        {
            ActionResult view = default(ActionResult);
            try
            {
                var configurationItem = m_ConfigurationItemRepository.Get(id);
                var newEdition = new ConfigurationItemEditionViewModel()
                {
                    ConfigurationItemId = configurationItem.Id
                };

                view = View("New", newEdition);

            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return view;
        }

        /// <summary>
        /// Returns a view for updating an edition
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var edition = PrimaryRepository.Get(id);
                var viewModel = ConvertToViewModel(edition);
         
                view = View("Update", viewModel);

            }
            catch(EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates the edition in the data store
        /// </summary>
        /// <param name="viewModel">view model to update</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Update1(ConfigurationItemEditionViewModel viewModel)
        {
            ActionResult view = View("Update", viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var edition = ConvertToDomainModel(viewModel);
                    //edition.ConfigurationItemId = edition.ConfigurationItem.Id;
                    PrimaryRepository.Save(edition);                   
                    view = RedirectToAction("Index", new { id = edition.ConfigurationItem.Id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return view;
        }
        
        /// <summary>
        /// Converts the domain model to the view model
        /// </summary>
        /// <param name="edition">Edition to convert</param>
        /// <returns>Configuration item edtion view model</returns>
        protected override ConfigurationItemEditionViewModel ConvertToViewModel(ConfigurationItemEdition edition)
        {
            var converter = new ConfigurationItemEditionModelConverter();
            var viewModel = converter.ToViewModel(edition);
            return viewModel;
        }

        /// <summary>
        /// Converts a view model to domain model
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected override ConfigurationItemEdition ConvertToDomainModel(ConfigurationItemEditionViewModel item)
        {
            var edition = new ConfigurationItemEdition(item.Id, item.Name);
            edition.SetConfigurationItem(m_ConfigurationItemRepository.Get(item.ConfigurationItemId));
            return edition;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ConfigurationItemEditionViewModel model)
        {
            return RedirectToAction("Index", new { id = model.ConfigurationItemId });
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected override ActionResult PrepareNewView(ConfigurationItemEditionViewModel model)
        {
            return View("New", model);
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ConfigurationItemEditionViewModel model)
        {
            return RedirectToAction("Index", new {id = model.ConfigurationItemId});
        }

        /// <summary>
        /// Prepares a view for updating an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override ActionResult PrepareUpdateView(ConfigurationItemEditionViewModel model)
        {
            return View("Update", model);         
        }
    }
}