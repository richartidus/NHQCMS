using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.ConfigurationItems;
using Nato.Cms.App.Web.Models.ImsHeaderLogos;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Configuration Item views.
    /// </summary>
    public class ConfigurationItemController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="ConfigurationItem"/> entities.
        /// </summary>
        private readonly ConfigurationItemService _configurationItemService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="configurationItemService">Service for interacting with <see cref="ConfigurationItem"/> entities.</param>
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ConfigurationItemService configurationItemService)
            : base(logger, unitOfWork)
        {
            _configurationItemService = configurationItemService;
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied.
        /// </summary>
        /// <param name="id">Id of the group to show configuration items for.</param>
        /// <returns>View showing active configuration items for a group.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var configurationItems = _configurationItemService
                .GetActiveForGroup(group)
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.Custodian.Name,
                    Name = configurationItem.Name
                });

            return View("Index", new ConfigurationItemListViewModel(group, configurationItems));
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied.
        /// </summary>
        /// <param name="id">Id of the group to show configuration items for.</param>
        /// <returns>View showing active configuration items for a group.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult Archived(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var configurationItems = _configurationItemService
                .GetArchivedForGroup(group)
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.Custodian.Name,
                    Name = configurationItem.Name
                });

            return View("Archived", new ConfigurationItemListViewModel(group, configurationItems));
        }

        /// <summary>
        /// Returns the view for archiving a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ConfigurationItem"/> to archive.</param>
        /// <returns>View for archiving a <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var configurationItem = _configurationItemService.Get(id);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian.Name,
                Name = configurationItem.Name,
                GroupId = configurationItem.Group.Id
            });
        }

        /// <summary>
        /// Processes a request to archive a <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the item to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ConfigurationItemArchiveViewModel viewModel)
        {
            var configurationItem = _configurationItemService.Get(viewModel.Id);
            _configurationItemService.Archive(configurationItem);

            return RedirectToAction("Index", new { id = configurationItem.Group.Id });
        }

        /// <summary>
        /// Returns the view for reinstating a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ConfigurationItem"/> to reinstate.</param>
        /// <returns>View for reinstating a <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var configurationItem = _configurationItemService.Get(id, true);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian.Name,
                Name = configurationItem.Name,
                GroupId = configurationItem.Group.Id
            });
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the item to reinstate.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ConfigurationItemArchiveViewModel viewModel)
        {
            var configurationItem = _configurationItemService.Get(viewModel.Id, true);
            _configurationItemService.Archive(configurationItem, false);

            return RedirectToAction("Index", new { id = configurationItem.Group.Id });
        }


        /// <summary>
        /// Gets a form to create a new <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="id">ID of the group to assoicate the <see cref="ConfigurationItem"/> with.</param>
        /// <returns>View containing the New form.</returns>
        [HttpGet]
        public ActionResult New(int id)
        {
            return View("New", new ConfigurationItemNewViewModel
            {
                GroupId = id,
                Custodians = new SelectList(
                    GetRepository<DocumentOwner>()
                        .Get()
                        .OrderByDescending(custodian => custodian.GetType().ToString())
                        .ThenBy(custodian => custodian.Name),
                    nameof(DocumentOwner.Id),
                    nameof(DocumentOwner.Name))
        });
        }

        /// <summary>
        /// Processes a request to create a new <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new item.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(
            [Bind(Exclude = nameof(ConfigurationItemNewViewModel.Custodians))] ConfigurationItemNewViewModel submittedModel)
        {
            submittedModel.Custodians = new SelectList(
                GetRepository<DocumentOwner>()
                    .Get()
                    .OrderByDescending(custodian => custodian.GetType().ToString())
                    .ThenBy(custodian => custodian.Name),
                nameof(DocumentOwner.Id),
                nameof(DocumentOwner.Name));
            ActionResult result = View("New", submittedModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModelBuilder = new ConfigurationItemDomainModelBuilder(UnitOfWork);
                    var domainModel = domainModelBuilder.SetViewModel(submittedModel).Build();
                    _configurationItemService.Save(domainModel);
                    result = RedirectToAction("Index", new { id = submittedModel.GroupId });
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the view to update a <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="id">Database ID of the <see cref="ConfigurationItem"/> to update.</param>
        /// <returns>View to update an <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var configurationItem = _configurationItemService.Get(id);
            return View("Update", new ConfigurationItemUpdateViewModel
            {
                Id = configurationItem.Id,
                GroupId = configurationItem.Group.Id,
                Name = configurationItem.Name,
                Abbreviation = configurationItem.Abbreviation,
                CustodianId = configurationItem.Custodian.Id,
                Custodians = new SelectList(
                    GetRepository<DocumentOwner>()
                        .Get()
                        .OrderByDescending(custodian => custodian.GetType().ToString())
                        .ThenBy(custodian => custodian.Name),
                    nameof(DocumentOwner.Id),
                    nameof(DocumentOwner.Name))
            });
        }

        /// <summary>
        /// Processes a request to update an <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ConfigurationItem"/> with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ConfigurationItemUpdateViewModel viewModel)
        {
            viewModel.Custodians = new SelectList(
                GetRepository<DocumentOwner>()
                    .Get()
                    .OrderByDescending(custodian => custodian.GetType().ToString())
                    .ThenBy(custodian => custodian.Name),
                nameof(DocumentOwner.Id),
                nameof(DocumentOwner.Name));
            ActionResult result = View("Update", viewModel);

            if (ModelState.IsValid)
            {
                var domainModelToUpdate = _configurationItemService.Get(viewModel.Id);
                var domainModelBuilder = new UpdateConfigurationItemDomainModelBuilder(UnitOfWork).SetDomainModel(domainModelToUpdate).SetViewModel(viewModel);
                try
                {
                    _configurationItemService.Save(domainModelBuilder.Build());
                    result = RedirectToAction("Index", new { id = domainModelToUpdate.Group.Id });
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }

        /////// <summary>
        /////// Returns a view for creating a new configuration item
        /////// </summary>
        /////// <returns></returns>
        ////[HttpGet]
        ////[RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        ////[GroupSideBar("id")]
        ////public ActionResult New(int id)
        ////{
        ////    var viewModel = new ConfigurationItemViewModel { GroupId = id };
        ////    AddAvailableCustodiansToViewBag();
        ////    return View("New", viewModel);
        ////}

        /////// <summary>
        /////// Override the base New action so we can add attributes to it.
        /////// </summary>
        ////[HttpPost]
        ////[RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "GroupId")]
        ////[GroupSideBar("id")]
        ////public override ActionResult New(ConfigurationItemViewModel model)
        ////{
        ////    return base.New(model);
        ////}

        /////// <summary>
        /////// Gets the update page for a configuration item. Needs this override so we can use attributes.
        /////// </summary>
        /////// <param name="id">ID of the configuration ID to update.</param>
        /////// <returns>View with form to update the configuration item.</returns>
        ////[HttpGet]
        ////[RequireInGroupWithPermission(
        ////    Permission.ChangeProposalManageConfigurationItems,
        ////    "id",
        ////    ResolverIdSource.ConfigurationItemId)]
        ////[GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        ////public override ActionResult Update(int id)
        ////{
        ////    return base.Update(id);
        ////}

        ////[HttpPost]
        ////[RequireInGroupWithPermission(
        ////    Permission.ChangeProposalManageConfigurationItems,
        ////    "id",
        ////    ResolverIdSource.ConfigurationItemId)]
        ////[GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        ////public override ActionResult Update(ConfigurationItemViewModel model)
        ////{
        ////    return base.Update(model);
        ////}

        /////// <summary>
        /////// Converts a view model into a domain model
        /////// </summary>
        /////// <param name="model">Model to convert</param>
        /////// <returns>Converted Model</returns>
        ////protected override ConfigurationItem ConvertToDomainModel(ConfigurationItemViewModel model)
        ////{
        ////    var domainModel = default(ConfigurationItem);

        ////    // Get related entities for assignment later.
        ////    var custodian = GetRepository<DocumentOwner>().Get(model.CustodianId);
        ////    var group = GetRepository<Group>().Get(model.GroupId);

        ////    if (model.Id == default(int))
        ////    {
        ////        // A new item is being created, create new domain model.
        ////        domainModel = new ConfigurationItem(model.Id, model.Name, model.Abbreviation, custodian)
        ////        {
        ////            Group = group
        ////        };
        ////    }
        ////    else
        ////    {
        ////        // An existing item is being updated, get it from the DB and update.
        ////        domainModel = UnitOfWork.GetRepository<ConfigurationItem>().Get(model.Id);
        ////        domainModel.Name = model.Name;
        ////        domainModel.Abbreviation = model.Abbreviation;
        ////        domainModel.Custodian = custodian;
        ////    }

        ////    return domainModel;
        ////}

        /////// <summary>
        /////// Converts the configuration item domain model into the view model
        /////// </summary>
        /////// <param name="item">Configuration item to convert</param>
        /////// <returns></returns>
        ////protected override ConfigurationItemViewModel ConvertToViewModel(ConfigurationItem item)
        ////{
        ////    var converter = new ConfigurationItemModelConverter(GetRepository<ConfigurationItemEdition>());
        ////    return converter.ToViewModel(item);
        ////}

        ////protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ConfigurationItemViewModel model)
        ////{
        ////    return RedirectToAction("Index", new { id = model.GroupId });
        ////}

        ////protected override ActionResult PrepareNewView(ConfigurationItemViewModel model)
        ////{
        ////    AddAvailableCustodiansToViewBag();
        ////    return View(model);
        ////}

        ////protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ConfigurationItemViewModel model)
        ////{
        ////    return RedirectToAction("Index", new { id = model.GroupId });
        ////}

        ////protected override ActionResult PrepareUpdateView(ConfigurationItemViewModel model)
        ////{
        ////    AddAvailableCustodiansToViewBag();
        ////    return View(model);
        ////}

        /////// <summary>
        /////// Prepares the Delete view.
        /////// </summary>
        /////// <param name="model">View model to use when preparing the view.</param>
        /////// <returns>The requested view.</returns>
        ////protected override ActionResult PrepareDeleteView(ConfigurationItemViewModel model)
        ////{
        ////    return View(model);
        ////}

        /////// <summary>
        /////// Actions to perform on a successful Delete action.
        /////// </summary>
        /////// <param name="model">View model to use when creating the result.</param>
        /////// <returns>Redirect to Index page.</returns>
        ////protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(ConfigurationItemViewModel model)
        ////{
        ////    return RedirectToAction("Index", new { id = model.GroupId });
        ////}

        /////// <summary>
        /////// Adds custodians to the view bag
        /////// </summary>
        ////private void AddAvailableCustodiansToViewBag()
        ////{
        ////    var custodians =
        ////        GetRepository<DocumentOwner>()
        ////            .Get()
        ////            .OrderByDescending(custodian => custodian.GetType().ToString())
        ////            .ThenBy(custodian => custodian.Name);
        ////    ViewBag.Custodians = custodians;
        ////}
    }
}
