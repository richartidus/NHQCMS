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

        public ConfigurationItemEditionController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IConfigurationItemEditionService configurationItemEditionService)
            : base(logger, unitOfWork)
        {
            _configurationItemEditionService = configurationItemEditionService
                ?? throw new ArgumentNullException(nameof(configurationItemEditionService), "Cannot be null."); ;
        }

        /// <summary>
        /// </summary>
        /// <param name="id">Id of the group item to manage editions for</param>
        /// <returns>View</returns>
        [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
        //[RequireInGroupWithPermission(
        //    Permission.ChangeProposalManageConfigurationItems,
        //    "id",
        //    ResolverIdSource.ConfigurationItemId)]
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
        [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
                    ConfigurationItemId = configurationItem.Id,
                    CanAssociate = true,
                    CanDelete = true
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
        [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        /// [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        /// [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        [RequireIsUserCustodianOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemEditionId)]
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
    }
}

//public class CustomPermissionsAttribute : BaseAuthorizeAttribute
//{
//    /// <summary>
//    /// The <see cref="NatoWorkingStructure"/> the user's <see cref="Group"/> <see cref="Account"/> requires.
//    /// </summary>
//    private readonly NatoWorkingStructure _requiredPermission;

//    /// <summary>
//    /// The name of the property which holds the ID to resolve the <see cref="Group"/> from.
//    /// </summary>
//    private readonly string _idProperty;

//    /// <summary>
//    /// The source object to resolve the <see cref="Group"/> ID from.
//    /// </summary>
//    private readonly ResolverIdSource _resolverIdSource;

//    /// <summary>
//    /// Initializes a new instance of the <see cref="CustomPermissionsAttribute"/> class.
//    /// </summary>
//    /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="Group"/> from.</param>
//    /// <param name="resolverIdSource">The source to resolve the <see cref="Group"/> ID from.</param>
//    /// <param name="requiredPermission">The <see cref="NatoWorkingStructure"/> the user's <see cref="Group"/> <see cref="Account"/> requires.</param>
//    public CustomPermissionsAttribute(NatoWorkingStructure requiredPermission, string idProperty, ResolverIdSource resolverIdSource = ResolverIdSource.GroupId)
//    {
//        _requiredPermission = requiredPermission;
//        _idProperty = idProperty;
//        _resolverIdSource = resolverIdSource;
//    }

    /// <summary>
    /// Adds group check with permission to the standard MVC authorization method.
    /// </summary>
    /// <param name="filterContext">The context the authorization is running in.</param>
    //public override void OnAuthorization(AuthorizationContext filterContext)
    //{
    //    base.OnAuthorization(filterContext);

    //    // Services are injected here; injecting in constructor causes caching issue.
    //    var kernel = NinjectHelper.GetDbResolverWithTransientScope();
    //    var unitOfWork = kernel.Get<UnitOfWork>();
    //    var logger = kernel.Get<ILogger>();

    //    // Fetch the current user.
    //    var currentUser = unitOfWork.GetRepository<User>()
    //        .GetByUsername(filterContext.HttpContext.User.Identity.Name);

    //    // Fetch the group resolver.
    //    var groupIdToResolve = FetchIdValue(filterContext, _idProperty);
    //    var groupResolverFactory = new GroupResolverFactory(unitOfWork);
    //    var groupResolver = groupResolverFactory.GetResolver(_resolverIdSource);




    //    if (filterContext != null)
    //    {
    //        filterContext.Result = GetAccessDeniedResult();
    //    }
    //}

    //public enum NatoWorkingStructure
    //{
    //    DLSS = 1,
    //    ACO = 2,
    //    ACT = 3,
    //    HoD = 4,
    //    Custodian = 5
    //}
//}