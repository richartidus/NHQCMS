using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.ConfigurationItems;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Logging;
using ConfigurationItemViewModel = Nato.Cms.App.Web.Models.ConfigurationItems.ConfigurationItemViewModel;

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
        /// Service for interacting with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Service for interacting with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="configurationItemService">Service for interacting with <see cref="ConfigurationItem"/> entities.</param>
        /// <param name="groupService">Service for interacting with <see cref="Group"/> entities.</param>
        /// <param name="documentOwnerService">Service for interacting with <see cref="DocumentOwner"/> entities.</param>
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ConfigurationItemService configurationItemService,
            GroupService groupService,
            DocumentOwnerService<DocumentOwner> documentOwnerService)
            : base(logger, unitOfWork)
        {
            _configurationItemService = configurationItemService;
            _groupService = groupService;
            _documentOwnerService = documentOwnerService;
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
            var group = _groupService.Get(id);
            var configurationItems = _configurationItemService
                .GetActiveForGroup(group)
                .Include(configurationItem => configurationItem.Editions)
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.Custodian.Name,
                    Name = configurationItem.Name,
                    Sponsored = configurationItem.Sponsored,
                    ContainsProposed = configurationItem.Editions
                        .Where(edition => !edition.Archived && edition.Proposed).Count() > 0
                });

            return View("Index", new ConfigurationItemListViewModel(group, configurationItems));
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied.
        /// </summary>
        /// <param name="id">Id of the group to show configuration items for.</param>
        /// <returns>View showing archived configuration items for a group.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult Archived(int id)
        {
            var group = _groupService.Get(id);
            var configurationItems = _configurationItemService
                .GetArchivedForGroup(group)
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.Custodian.Name,
                    Name = configurationItem.Name,
                    Sponsored = configurationItem.Sponsored
                });

            return View("Archived", new ConfigurationItemListViewModel(group, configurationItems));
        }

        /// <summary>
        /// Returns the view for archiving a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ConfigurationItem"/> to archive.</param>
        /// <returns>View for archiving a <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Archive(int id)
        {
            var configurationItem = _configurationItemService.Get(id);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian.Name,
                Name = configurationItem.Name,
                Sponsored = configurationItem.Sponsored,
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            nameof(ConfigurationItemArchiveViewModel.Id),
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar(nameof(ConfigurationItemArchiveViewModel.Id), ResolverIdSource.ConfigurationItemId)]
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Reinstate(int id)
        {
            var configurationItem = _configurationItemService.Get(id, true);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian.Name,
                Name = configurationItem.Name,
                Sponsored = configurationItem.Sponsored,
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            nameof(ConfigurationItemArchiveViewModel.Id),
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar(nameof(ConfigurationItemArchiveViewModel.Id), ResolverIdSource.ConfigurationItemId)]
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
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, "id")]
        [GroupSideBar("id")]
        public ActionResult New(int id)
        {
            return View("New", new ConfigurationItemNewViewModel
            {
                GroupId = id,
                Custodians = GetCustodiansSelectList()
            });
        }

        /// <summary>
        /// Processes a request to create a new <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new item.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, nameof(ConfigurationItemNewViewModel.GroupId))]
        [GroupSideBar(nameof(ConfigurationItemNewViewModel.GroupId))]
        public ActionResult New(
            [Bind(Exclude = nameof(ConfigurationItemNewViewModel.Custodians))] ConfigurationItemNewViewModel submittedModel)
        {
            submittedModel.Custodians = GetCustodiansSelectList();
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            nameof(ConfigurationItemUpdateViewModel.Id),
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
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
                Custodians = GetCustodiansSelectList(),
                Sponsored = configurationItem.Sponsored
            });
        }

        /// <summary>
        /// Processes a request to update an <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ConfigurationItem"/> with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageConfigurationItems, nameof(ConfigurationItemUpdateViewModel.Id), ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar(nameof(ConfigurationItemUpdateViewModel.Id), ResolverIdSource.ConfigurationItemId)]
        public ActionResult Update(ConfigurationItemUpdateViewModel viewModel)
        {
            viewModel.Custodians = GetCustodiansSelectList();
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

        /// <summary>
        /// Returns the view for creating a new baseline for a <see cref="ConfigurationItem"/> entity.
        /// </summary>
        /// <param name="id">Id for the <see cref="ConfigurationItem"/> to create a new baseline for.</param>
        /// <returns>View for creating a new baseline for a <see cref="ConfigurationItem"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            "id",
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult CreateNewBaseline(int id)
        {
            var configurationItem = _configurationItemService.Get(id);

            return View(new ConfigurationItemNewBaselineViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian.Name,
                Name = configurationItem.Name,
                Sponsored = configurationItem.Sponsored,
                GroupId = configurationItem.Group.Id,
                ContainsProposed = configurationItem.Editions
                        .Where(edition => !edition.Archived && edition.Proposed).Count() > 0,
                ChangeProposalsList = GetChangeProposalCheckList(configurationItem.Id),
            });
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/>s to use for change proposal check list.
        /// </summary>
        /// <param name="configurationItemId">Id for <see cref="ConfigurationItem"/>.</param>
        /// <returns>Populated select list.</returns>
        private List<CheckableListTableViewModel> GetChangeProposalCheckList(int configurationItemId)
        {
            List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                .UnderlyingDbSet()
                .Where(cp => cp.ConfigurationItem.Id == configurationItemId)
                .ToList();

            int? proposedConfigurationItemEditionId = GetRepository<ConfigurationItemEdition>()
                .UnderlyingDbSet()
                .Where(cie => cie.ConfigurationItem.Id == configurationItemId && !cie.Archived && cie.Proposed)
                .FirstOrDefault()?
                .Id;

            List<int> associatedChangeProposalIds = GetRepository<ChangeProposal>()
                    .UnderlyingDbSet()
                    .Where(cp => cp.EditionIncorporatedIn.Id == (proposedConfigurationItemEditionId ?? -1))
                    .Select(cp => cp.Id)
                    .ToList();

            List<string> sectionLetters = new List<string> { "F" };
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
        /// Gets the select list to use for custodian drop-downs.
        /// </summary>
        /// <returns>Populated select list.</returns>
        private SelectList GetCustodiansSelectList()
        {
            return new SelectList(
                _documentOwnerService
                    .GetAll()
                    .ToList()
                    .OrderByDescending(custodian => custodian.GetType().ToString())
                    .ThenBy(custodian => custodian.Name),
                nameof(DocumentOwner.Id),
                nameof(DocumentOwner.Name));
        }
    }
}
