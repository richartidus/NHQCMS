using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the configuration item edition views
    /// </summary>
    public class ConfigurationItemEditionController
        : StandardMvcControllerBase<ConfigurationItemEditionViewModel, ConfigurationItemEdition>
    {
        public ConfigurationItemEditionController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Returns view containing all editions for a given configuratin item
        /// </summary>
        /// <param name="id">Id of the configuration item to manage editions for</param>
        /// <returns>View</returns>
        [RequireGroupPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            GroupIdSource.ConfigurationItemId)]
        [GroupSideBar("id", GroupIdSource.ConfigurationItemId)]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var configurationItem = GetRepository<ConfigurationItem>().Get(id);

                var converter = new ConfigurationItemModelConverter(GetRepository<ConfigurationItemEdition>());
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
        [RequireGroupPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            GroupIdSource.ConfigurationItemId)]
        [GroupSideBar("id", GroupIdSource.ConfigurationItemId)]
        public ActionResult New(int id)
        {
            ActionResult view;
            try
            {
                var configurationItem = GetRepository<ConfigurationItem>().Get(id);
                var newEdition = new ConfigurationItemEditionViewModel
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
        /// Override the base New action so we can add attributes to it.
        /// </summary>
        [HttpPost]
        [RequireGroupPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "ConfigurationItemId",
            GroupIdSource.ConfigurationItemId)]
        [GroupSideBar("id", GroupIdSource.ConfigurationItemId)]
        public override ActionResult New(ConfigurationItemEditionViewModel model)
        {
            return base.New(model);
        }

        /// <summary>
        /// Overrides the base Update method so attributes can be used.
        /// </summary>
        /// <param name="id">ID of the configuration item edition to update.</param>
        /// <returns>View to update the configuration item edition.</returns>
        [RequireGroupPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            GroupIdSource.ConfigurationItemEditionId)]
        [GroupSideBar("id", GroupIdSource.ConfigurationItemEditionId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// Overrides the base Update method so attributes can be used.
        /// </summary>
        /// <param name="model">Model to update the configuration item edition with.</param>
        /// <returns>View model with the outcome of the update.</returns>
        [RequireGroupPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "Id",
            GroupIdSource.ConfigurationItemEditionId)]
        [GroupSideBar("id", GroupIdSource.ConfigurationItemEditionId)]
        public override ActionResult Update(ConfigurationItemEditionViewModel model)
        {
            return base.Update(model);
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
            edition.SetConfigurationItem(GetRepository<ConfigurationItem>().Get(item.ConfigurationItemId));
            return edition;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(
            ConfigurationItemEditionViewModel model)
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
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(
            ConfigurationItemEditionViewModel model)
        {
            return RedirectToAction("Index", new { id = model.ConfigurationItemId });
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

        /// <summary>
        /// Prepares the Delete view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareDeleteView(ConfigurationItemEditionViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Delete action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(
            ConfigurationItemEditionViewModel model)
        {
            return RedirectToAction("Index", new { id = model.ConfigurationItemId });
        }
    }
}
