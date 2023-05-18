using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.ConfigurationItemEditions;
using Nato.Cms.App.Web.Models.ConfigurationItems;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Service for interacting with <see cref="ConfigurationItem"/> entities.
        /// </summary>
        private readonly IConfigurationItemEditionService _configurationItemEditionService;

        /// <summary>
        /// Service for interacting with <see cref="ChangeProposal" /> entities.
        /// </summary>
        private readonly IChangeProposalService _changeProposalService;

        /// <param name="logger"></param>
        /// <param name="unitOfWork"></param>
        /// <param name="configurationItemEditionService"></param>
        public ConfigurationItemEditionController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IConfigurationItemEditionService configurationItemEditionService,
            IChangeProposalService changeProposalService)
            : base(logger, unitOfWork)
        {
            _configurationItemEditionService = configurationItemEditionService
                ?? throw new ArgumentNullException(nameof(configurationItemEditionService), "Cannot be null."); 

            _changeProposalService = changeProposalService
                ?? throw new ArgumentNullException(nameof(changeProposalService), "Cannot be null.");
        }

        /// <summary>
        /// </summary>
        /// <param name="id">Id of the group item to manage editions for</param>
        /// <returns>View</returns>
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Index(int id)
        {
            ActionResult view;

            try
            {
                var configurationItem = GetRepository<ConfigurationItem>().Get(id);
                var currentUser = GetCurrentUser();

                var converter = new ConfigurationItemModelConverter(GetRepository<ConfigurationItemEdition>(), GetRepository<ChangeProposal>());
                var viewModel = converter.ToViewModel(configurationItem, currentUser);
                viewModel.CanCreateNew = IsCustodian(configurationItem);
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult New(int id)
        {
            ActionResult view;
            try
            {
                var configurationItem = GetRepository<ConfigurationItem>().Get(id);
                var newEdition = new ConfigurationItemEditionViewModel
                {
                    ConfigurationItemId = configurationItem.Id,
                    CanAssociate = IsCustodian(configurationItem),
                    CanDelete = IsCustodian(configurationItem)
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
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
        [RequireIsUserCustodianOrHoDOfGroupEditionsPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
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
         [RequireIsUserCustodianOrHoDOfGroupEditionsPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        [RequireIsUserCustodianOrHoDOfGroupEditionsPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar(
            "id",
            ResolverIdSource.ConfigurationItemEditionId)]
        public ActionResult AssociateChangeProposals(int id)
        {
            // Get the configuration item edition.
            var configurationEditionItem = _configurationItemEditionService.Get(id);

            // Get a list of Ids for change proposals that are already associated with this edition.
            var associatedChangeProposals = _changeProposalService.GetChangeProposalsForEdition(id);

            IEnumerable<int> associatedChangeProposalIds = associatedChangeProposals.Select(x => x.Id);

            // Create viewmodel.
            EditionChangeProposalsViewModel vm = new EditionChangeProposalsViewModel();

            // Set properties on viewmodel.
            vm.Id = configurationEditionItem.Id;
            vm.ConfigurationItemId = configurationEditionItem.ConfigurationItem.Id;
            vm.EditionName = configurationEditionItem.Name;

            var changeProposals = GetChangeProposalCheckList(vm.ConfigurationItemId, vm.Id);
            foreach (var cp in changeProposals)
            {
                EditionChangeProposalsItemViewModel item = new EditionChangeProposalsItemViewModel();

                // Set the item (table row) properties.
                item.Id = cp.Id;
                item.ChangeProposalNumber = cp.ChangeProposalNumber;
                item.ChangeProposalTitle = cp.Label;
                item.Section = cp.DocumentSection;

                // Set IsSelected true if this change proposal is already associated, otherwise
                item.IsSelected = (associatedChangeProposalIds.Contains(item.Id));
                vm.ChangeProposals.Add(item);
            }

            return View(vm);
        }

        /// <summary>
        /// Returns the view for creating a new baseline for a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ConfigurationItem"/> with.</param>
        /// <param name="command">The command the submit is being made with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireIsUserCustodianOrHoDOfGroupEditionsPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id",ResolverIdSource.ConfigurationItemEditionId)]
        public ActionResult AssociateChangeProposals(EditionChangeProposalsViewModel viewModel)
        {
            List<int> checkedChangeProposalIds = new List<int>();

            checkedChangeProposalIds = viewModel.ChangeProposals
                .Where(changeProposal => changeProposal.IsSelected)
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
        private List<CheckableListTableChangeProposalExtensionViewModel> GetChangeProposalCheckList(int configurationItemId, int configurationItemEditionId)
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

            List<string> sectionLetters = new List<string> { "F", "G", "I" };

            return changeProposals
                .Where(cp => sectionLetters.Contains(cp.CurrentSectionLetter()))
                .Select(changeProposal => new CheckableListTableChangeProposalExtensionViewModel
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

        private bool IsCustodian(ConfigurationItem configurationItem)
        {
            if (configurationItem.Custodian != null && configurationItem.Custodian.Id > 0)
            {
                return configurationItem.Custodian.Id == GetCurrentUser().Id ? true : false;
            }

            return false;
        }
    }
}