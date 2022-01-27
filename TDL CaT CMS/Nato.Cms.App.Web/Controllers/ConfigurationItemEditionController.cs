using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.ConfigurationItemEditions;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the configuration item edition views
    /// </summary>
    public class ConfigurationItemEditionController
        : StandardMvcControllerBase<ConfigurationItemEditionViewModel, ConfigurationItemEdition>
    {

        /// <summary>
        /// Service for interacting with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Service for interacting with <see cref="ConfigurationItem"/> entities.
        /// </summary>
        private readonly IConfigurationItemEditionService _configurationItemEditionService;

        public ConfigurationItemEditionController(
            ILogger logger,
            UnitOfWork unitOfWork,
            GroupService groupService,
            IConfigurationItemEditionService configurationItemEditionService)
            : base(logger, unitOfWork)
        {
            _configurationItemEditionService = configurationItemEditionService
                ?? throw new ArgumentNullException(nameof(configurationItemEditionService), "Cannot be null.");
            _groupService = groupService; 
        }

        /// <summary>
        /// Returns view containing all editions for a given configuratin item
        /// </summary>
        /// <param name="id">Id of the configuration item to manage editions for</param>
        /// <returns>View</returns>
        //[RequireInGroupWithPermission(
            //Permission.ChangeProposalManageConfigurationItems,
            //"id",
            //ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Index(int id)
        {
            ActionResult view;
            try
            {
                var configurationItem = GetRepository<ConfigurationItem>().Get(id);
                var currentUser = GetCurrentUser();
                var group = _groupService.Get(id);
                var authorised = CurrentUserHasPermission(group, Permission.ChangeProposalManageConfigurationItems);
                var converter = new ConfigurationItemModelConverter(GetRepository<ConfigurationItemEdition>(), GetRepository<ChangeProposal>());
                var viewModel = converter.ToViewModel(configurationItem, currentUser, authorised);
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
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "id",
        //    ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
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
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "ConfigurationItemId",
        //    ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public override ActionResult New(ConfigurationItemEditionViewModel model)
        {
            return base.New(model);
        }

        /// <summary>
        /// Overrides the base Update method so attributes can be used.
        /// </summary>
        /// <param name="id">ID of the configuration item edition to update.</param>
        /// <returns>View to update the configuration item edition.</returns>
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "id",
        //    ResolverIdSource.ConfigurationItemEditionId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemEditionId)]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// Overrides the base Update method so attributes can be used.
        /// </summary>
        /// <param name="model">Model to update the configuration item edition with.</param>
        /// <returns>View model with the outcome of the update.</returns>
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "Id",
        //    ResolverIdSource.ConfigurationItemEditionId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemEditionId)]
        public override ActionResult Update(ConfigurationItemEditionViewModel model)
        {
            return base.Update(model);
        }

        /// <summary>
        /// Returns the view for creating a new baseline for a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ConfigurationItem"/> to create a new baseline for.</param>
        /// <returns>View for creating a new baseline for a <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "id",
        //    ResolverIdSource.ConfigurationItemEditionId)]
        [GroupSideBar(
            "id",
            ResolverIdSource.ConfigurationItemEditionId)]
        public ActionResult AssociateChangeProposals(int id)
        {
            var configurationEditionItem = _configurationItemEditionService.Get(id);

            return View(new ConfigurationItemEditionAssociatedChangeProposalViewModel()
            {
                Id = configurationEditionItem.Id,
                ConfigurationItemId = configurationEditionItem.ConfigurationItem.Id,
                Name = configurationEditionItem.Name,
                ChangeProposalsList = GetChangeProposalCheckList(configurationEditionItem.ConfigurationItem.Id, configurationEditionItem.Id),
            });
        }

        /// <summary>
        /// Returns the view for creating a new baseline for a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ConfigurationItem"/> with.</param>
        /// <param name="command">The command the submit is being made with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "id",
        //    ResolverIdSource.ConfigurationItemEditionId)]
        [GroupSideBar(
            "id",
            ResolverIdSource.ConfigurationItemEditionId)]
        public ActionResult AssociateChangeProposals(ConfigurationItemEditionAssociatedChangeProposalViewModel viewModel)
        {
            List<int> checkedChangeProposalIds = new List<int>();

            checkedChangeProposalIds = viewModel.ChangeProposalsList
                .Where(changeProposal => changeProposal.Checked)
                .Select(changeProposal => changeProposal.Id)
                .ToList();

            ConfigurationItemEdition selectedConfigurationItemEdition = GetRepository<ConfigurationItemEdition>()
                .UnderlyingDbSet()
                .Where(configurationItemEdition =>
                    configurationItemEdition.Id == viewModel.Id)
                .FirstOrDefault();

            foreach (int checkedChangeProposalId in checkedChangeProposalIds)
            {
                ChangeProposal changeProposal = GetRepository<ChangeProposal>()
                    .Get(checkedChangeProposalId);
                changeProposal.EditionIncorporatedIn = selectedConfigurationItemEdition;
                GetRepository<ChangeProposal>()
                    .Save(changeProposal);
            }

            List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                .UnderlyingDbSet()
                .Where(changeProposal =>
                    changeProposal.EditionIncorporatedIn.Id == viewModel.Id &&
                    !checkedChangeProposalIds.Contains(changeProposal.Id))
                .ToList();

            foreach (ChangeProposal changeProposal in changeProposals)
            {
                changeProposal.EditionIncorporatedIn = null;
                GetRepository<ChangeProposal>()
                    .Save(changeProposal);
            }

            return RedirectToAction("Index", new { id = viewModel.ConfigurationItemId });
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/>s to use for change proposal check list.
        /// </summary>
        /// <param name="configurationItemId">Id for <see cref="ConfigurationItem"/>.</param>
        /// <param name="configurationItemEditionId">Id for <see cref="ConfigurationItemEdition"/>.</param>
        /// <returns>Populated select list.</returns>
        private List<CheckableListTableViewModel> GetChangeProposalCheckList(int configurationItemId, int configurationItemEditionId)
        {
            List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                .UnderlyingDbSet()
                .Where(changeProposal =>
                    changeProposal.ConfigurationItem.Id == configurationItemId &&
                    (
                        changeProposal.EditionIncorporatedIn == null ||
                        changeProposal.EditionIncorporatedIn.Id == configurationItemEditionId))
                .ToList();

            List<int> associatedChangeProposalIds = GetRepository<ChangeProposal>()
                    .UnderlyingDbSet()
                    .Where(changeProposal =>
                        changeProposal.EditionIncorporatedIn.Id == configurationItemEditionId)
                    .Select(changeProposal =>
                        changeProposal.Id)
                    .ToList();

            List<string> sectionLetters = new List<string> { "F" };

            var currentUser = GetCurrentUser();

            if (currentUser.SuperUser || currentUser.IsNatoSupportStaff())
            {
                sectionLetters.AddRange(new List<string> { "G", "I" });
            }

            return changeProposals
                .Where(cp => sectionLetters.Contains(cp.CurrentSectionLetter()))
                .Select(changeProposal => new CheckableListTableViewModel
                {
                    Id = changeProposal.Id,
                    Label = changeProposal.Title,
                    ChangeProposalNumber = changeProposal.DocumentName,
                    DocumentSection = changeProposal.CurrentSectionLetter(),
                    Checked = associatedChangeProposalIds.Contains(changeProposal.Id)
                })
                .OrderBy(changeProposal => changeProposal.Label)
                .ToList();
        }

        /// <summary>
        /// Converts the domain model to the view model
        /// </summary>
        /// <param name="edition">Edition to convert</param>
        /// <returns>Configuration item edtion view model</returns>
        protected override ConfigurationItemEditionViewModel ConvertToViewModel(ConfigurationItemEdition edition)
        {
            var converter = new ConfigurationItemEditionModelConverter(GetRepository<ChangeProposal>());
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
            edition.ConfigurationItem = GetRepository<ConfigurationItem>().Get(item.ConfigurationItemId);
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

        /// <summary>
        /// Determines if the currently logged in user has a specific permission.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>Result of query</returns>
        private bool CurrentUserHasPermission(Group group, Permission permission)
        {
            var hasPermission = false;

            try
            {
                hasPermission = UserHasGroupPermission(GetCurrentUser(), group, permission);
            }
            catch (GroupAccountNotFoundException)
            {
                // User is not in the group (i.e. they are a collaborator).
            }

            return hasPermission;
        }

    }
}
