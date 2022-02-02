using System;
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
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Service for interacting with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Service for interacting with <see cref="AdditionalAccountRole"/> entities.
        /// </summary>
        private readonly IAdditionalAccountRoleService _additionalAccountRoleService;

        /// <summary>
        /// Service for interacting with <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        private readonly IMultinationalOrganisationService _multinationalOrganisationService;

        /// <summary>
        /// Service for interacting with <see cref="Nation"/> entities.
        /// </summary>
        private readonly INationService _nationService;

        /// <summary>
        /// Service for interacting with <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly INatoAgencyService _natoAgencyService;

        /// <summary>
        /// Service for interacting with <see cref="NatoBody"/> entities.
        /// </summary>
        private readonly INatoBodyService _natoBodyService;

        /// <summary>
        /// Service for interacting with <see cref="SupportStaffService"/> entities.
        /// </summary>
        private readonly ISupportStaffService _supportStaffService;

        private readonly INatoRankTitleService _natoRankTitleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="configurationItemService">Service for interacting with <see cref="ConfigurationItem"/> entities.</param>
        /// <param name="groupService">Service for interacting with <see cref="Group"/> entities.</param>
        /// <param name="documentOwnerService">Service for interacting with <see cref="DocumentOwner"/> entities.</param>
        /// <param name="accountService">Service for interacting with <see cref="Account"/> entities.</param>
        /// <param name="additionalAccountRoleService">Service for interacting with <see cref="AdditionalAccountRole"/> entities.</param>
        /// <param name="multinationalOrganisationService">Service for interacting with <see cref="MultinationalOrganisation"/> entities.</param>
        /// <param name="nationService">Service for interacting with <see cref="Nation"/> entities.</param>
        /// <param name="natoAgencyService">Service for interacting with <see cref="NatoAgency"/> entities.</param>
        /// <param name="natoBodyService">Service for interacting with <see cref="NatoBody"/> entities.</param>
        /// <param name="supportStaffService">Service for interacting with <see cref="SupportStaff"/> entities.</param>
        /// <param name="natoRankTitleService">Service for interacting with <see cref="NatoRankTitle"/> entities.</param>
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ConfigurationItemService configurationItemService,
            GroupService groupService,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            IAccountService accountService,
            IAdditionalAccountRoleService additionalAccountRoleService,
            IMultinationalOrganisationService multinationalOrganisationService,
            INationService nationService,
            INatoAgencyService natoAgencyService,
            INatoBodyService natoBodyService,
            ISupportStaffService supportStaffService,
            INatoRankTitleService natoRankTitleService)
            : base(logger, unitOfWork)
        {
            _configurationItemService = configurationItemService;
            _groupService = groupService;
            _documentOwnerService = documentOwnerService;
            _accountService = accountService;
            _additionalAccountRoleService = additionalAccountRoleService;
            _multinationalOrganisationService = multinationalOrganisationService;
            _nationService = nationService;
            _natoAgencyService = natoAgencyService;
            _natoBodyService = natoBodyService;
            _supportStaffService = supportStaffService;
            _natoRankTitleService = natoRankTitleService;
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
            return View("Index", BuildConfigurationItemListViewModel(id, false));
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
            return View("Archived", BuildConfigurationItemListViewModel(id, true));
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
                Custodian = new NatoWorkingStructureAccount(configurationItem.DocumentOwner, configurationItem.Custodian),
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
                Custodian = new NatoWorkingStructureAccount(configurationItem.DocumentOwner, configurationItem.Custodian),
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
                Custodians = GetCustodiansSelectList(id)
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
            submittedModel.Custodians = GetCustodiansSelectList(submittedModel.GroupId);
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
            var vm = new ConfigurationItemUpdateViewModel
            {
                Id = configurationItem.Id,
                GroupId = configurationItem.Group.Id,
                Name = configurationItem.Name,
                Abbreviation = configurationItem.Abbreviation,
                DocumentOwnerId = configurationItem.DocumentOwner.Id,
                CustodianId = configurationItem.Custodian == null ? 0 : configurationItem.Custodian.Id,
                Custodians = NewGetCustodiansSelectList(configurationItem),
                Sponsored = configurationItem.Sponsored
            };

            return View("Update", new ConfigurationItemUpdateViewModel
            {
                Id = configurationItem.Id,
                GroupId = configurationItem.Group.Id,
                Name = configurationItem.Name,
                Abbreviation = configurationItem.Abbreviation,
                DocumentOwnerId = configurationItem.DocumentOwner.Id,
                CustodianId = configurationItem.Custodian == null ? 0 : configurationItem.Custodian.Id,
                Custodians = NewGetCustodiansSelectList(configurationItem),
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
        [RequireInGroupWithPermission(
            Permission.ChangeProposalManageConfigurationItems,
            nameof(ConfigurationItemUpdateViewModel.Id),
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar(nameof(ConfigurationItemUpdateViewModel.Id), ResolverIdSource.ConfigurationItemId)]
        public ActionResult Update(ConfigurationItemUpdateViewModel viewModel)
        {
            viewModel.Custodians = GetCustodiansSelectList(viewModel.GroupId, viewModel.Id);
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
                Custodian = new NatoWorkingStructureAccount(configurationItem.DocumentOwner, configurationItem.Custodian),
                Name = configurationItem.Name,
                Sponsored = configurationItem.Sponsored,
                GroupId = configurationItem.Group.Id,
                ContainsProposed = configurationItem.Editions
                        .Where(edition =>
                            !edition.Archived &&
                            edition.Status == EditionStatus.Proposal)
                        .Any(),
                ProposedEditionName = configurationItem.Editions
                        .Where(edition =>
                            !edition.Archived &&
                            edition.Status == EditionStatus.Proposal)
                        .FirstOrDefault()?
                        .Name ?? string.Empty,
                ChangeProposalsList = GetChangeProposalCheckList(configurationItem.Id),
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
            ResolverIdSource.ConfigurationItemId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult CreateNewBaseline(ConfigurationItemNewBaselineViewModel viewModel, string command)
        {
            ActionResult result = View(viewModel);

            List<int> checkedChangeProposalIds = new List<int>();

            if (ModelState.IsValid)
            {
                viewModel.ChangeProposalsList = viewModel.ChangeProposalsList ?? new List<CheckableListTableViewModel>();

                checkedChangeProposalIds = viewModel.ChangeProposalsList
                    .Where(changeProposal => changeProposal.Checked)
                    .Select(changeProposal => changeProposal.Id)
                    .ToList();

                if (command.ToLower() == "complete")
                {
                    if (checkedChangeProposalIds.Count == 0)
                    {
                        ModelState.AddModelError("noChangeProposals", "You must select at least 1 change proposal to be able to complete");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                ConfigurationItemEdition proposedConfigurationItemEdition = GetRepository<ConfigurationItemEdition>()
                .UnderlyingDbSet()
                .Where(configurationItemEdition =>
                    configurationItemEdition.ConfigurationItem.Id == viewModel.Id &&
                    !configurationItemEdition.Archived &&
                    configurationItemEdition.Status == EditionStatus.Proposal)
                .FirstOrDefault();

                if (proposedConfigurationItemEdition is null)
                {
                    ConfigurationItemEdition configurationItemEdition = new ConfigurationItemEdition(viewModel.ProposedEditionName)
                    {
                        ConfigurationItem = GetRepository<ConfigurationItem>()
                            .Get(viewModel.Id),
                        Status = EditionStatus.Proposal
                    };
                    GetRepository<ConfigurationItemEdition>()
                        .Save(configurationItemEdition);

                    proposedConfigurationItemEdition = configurationItemEdition;
                }
                else
                {
                    proposedConfigurationItemEdition.Name = viewModel.ProposedEditionName;
                    GetRepository<ConfigurationItemEdition>()
                        .Save(proposedConfigurationItemEdition);
                }

                foreach (int checkedChangeProposalId in checkedChangeProposalIds)
                {
                    ChangeProposal changeProposal = GetRepository<ChangeProposal>()
                        .Get(checkedChangeProposalId);
                    changeProposal.EditionIncorporatedIn = proposedConfigurationItemEdition;
                    GetRepository<ChangeProposal>()
                        .Save(changeProposal);
                }

                List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                    .UnderlyingDbSet()
                    .Where(changeProposal =>
                        changeProposal.ConfigurationItem.Id == viewModel.Id &&
                        changeProposal.EditionIncorporatedIn.Id == proposedConfigurationItemEdition.Id &&
                        !checkedChangeProposalIds.Contains(changeProposal.Id))
                    .ToList();

                foreach (ChangeProposal changeProposal in changeProposals)
                {
                    changeProposal.EditionIncorporatedIn = null;
                    GetRepository<ChangeProposal>()
                        .Save(changeProposal);
                }

                if (command.ToLower() == "complete")
                {
                    Section sectionI = GetRepository<Section>()
                        .UnderlyingDbSet()
                        .Where(section =>
                            section.Name == "I")
                        .FirstOrDefault();

                    foreach (int checkedChangeProposalId in checkedChangeProposalIds)
                    {
                        var changeProposal = GetRepository<ChangeProposal>()
                            .Get(checkedChangeProposalId);
                        var section = GetRepository<Section>()
                            .Get(sectionI.Id);

                        Movement history = new Movement(changeProposal, section, null)
                        {
                            MovedTime = DateTime.Now
                        };

                        GetRepository<Movement>()
                            .Save(history);
                    }

                    proposedConfigurationItemEdition.Status = EditionStatus.None;
                    GetRepository<ConfigurationItemEdition>()
                        .Save(proposedConfigurationItemEdition);
                }

                result = RedirectToAction("Index", new { id = viewModel.GroupId });
            }

            return result;
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/>s to use for change proposal check list.
        /// </summary>
        /// <param name="configurationItemId">Id for <see cref="ConfigurationItem"/>.</param>
        /// <returns>Populated select list.</returns>
        private List<CheckableListTableViewModel> GetChangeProposalCheckList(int configurationItemId)
        {
            int? proposedConfigurationItemEditionId = GetRepository<ConfigurationItemEdition>()
                .UnderlyingDbSet()
                .Where(configurationItemEdition =>
                    configurationItemEdition.ConfigurationItem.Id == configurationItemId &&
                    !configurationItemEdition.Archived &&
                    configurationItemEdition.Status == EditionStatus.Proposal)
                .FirstOrDefault()?
                .Id;

            List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                .UnderlyingDbSet()
                .Where(changeProposal =>
                    changeProposal.ConfigurationItem.Id == configurationItemId &&
                    (
                        changeProposal.EditionIncorporatedIn == null ||
                        changeProposal.EditionIncorporatedIn.Id == proposedConfigurationItemEditionId))
                .ToList();

            List<int> associatedChangeProposalIds = GetRepository<ChangeProposal>()
                    .UnderlyingDbSet()
                    .Where(changeProposal =>
                        changeProposal.EditionIncorporatedIn.Id == (proposedConfigurationItemEditionId ?? -1))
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
        /// Gets the select list to use for custodian drop-downs.
        /// </summary>
        /// <param name="groupId">The group id the custodians list must be generated for.</param>
        /// <param name="configurationItemId">The current configuration item id to make sure the existing custodian appears in the list.</param>
        /// <returns>Populated select list.</returns>
        private SelectList GetCustodiansSelectList(int groupId, int? configurationItemId = null)
        {
            List<NatoWorkingStructureAccount> natoWorkingStructureAccounts = new List<NatoWorkingStructureAccount>();

            // Retrieve all accounts that are associated with the group
            IQueryable<Account> groupAccounts = _accountService
                .GetAll()
                .Where(account => account.GroupId == groupId)
                .OrderBy(account => account.User.FirstName)
                .ThenBy(account => account.User.LastName);

            // Retrieve all the accounts with the associated additional acount roles
            var additionalAccountRoleAccounts = _additionalAccountRoleService
                .GetAll()
                .Join(
                    groupAccounts,
                    additionalAccountRole => additionalAccountRole.Id,
                    groupAccount => groupAccount.AdditionalAccountRole.Id,
                    (additionalAccountRole, groupAccount) => new { additionalAccountRole, groupAccount })
                .ToList();

            // Retrieve all the accounts with associated multinational organisations
            var multinationalOrganisationAccounts = _multinationalOrganisationService
                .GetAll()
                .OrderBy(multinationalOrganisation => multinationalOrganisation.Name)
                .Join(
                    groupAccounts,
                    multinationalOrganisation => multinationalOrganisation.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (multinationalOrganisation, groupAccount) => new { multinationalOrganisation, groupAccount })
                .ToList();

            // Retrieve all the accounts with the associated nations
            var nationAccounts = _nationService
                .GetAll()
                .OrderBy(nation => nation.Name)
                .Join(
                    groupAccounts,
                    nation => nation.Id,
                    groupAccount => groupAccount.User.Nationality.Id,
                    (nation, groupAccount) => new { nation, groupAccount })
                .ToList();

            // Retrieve all the accounts with the associated NATO bodies
            var natoBodyAccounts = _natoBodyService
                .GetAll()
                .OrderBy(natoBody => natoBody.Name)
                .Join(
                    groupAccounts,
                    natoBody => natoBody.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (natoBody, groupAccount) => new { natoBody, groupAccount })
                .ToList();

            // Retrieve all the accounts with associated support staff
            var supportStaffAccounts = _supportStaffService
                .GetAll()
                .OrderBy(supportStaff => supportStaff.Name)
                .Join(
                    groupAccounts,
                    supportStaff => supportStaff.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (supportStaff, groupAccount) => new { supportStaff, groupAccount })
                .ToList();

            if (ShowAllConfigurationItems())
            {
                // Select all the HoDs associated with additional acount roles
                natoWorkingStructureAccounts.AddRange(additionalAccountRoleAccounts
                    .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(additionalAccountRoleAccount => new NatoWorkingStructureAccount(additionalAccountRoleAccount.additionalAccountRole, additionalAccountRoleAccount.groupAccount))
                    .ToList());

                // Select all the multinational organisations
                natoWorkingStructureAccounts.AddRange(multinationalOrganisationAccounts
                    .Select(multinationalOrganisationAccount => new NatoWorkingStructureAccount(multinationalOrganisationAccount.multinationalOrganisation, multinationalOrganisationAccount.groupAccount))
                    .ToList());

                // Select all the HoDs associated with nations
                natoWorkingStructureAccounts.AddRange(nationAccounts
                    .Where(nationAccount => nationAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                    .ToList());

                // Select all the HoDs associated with NATO bodies
                natoWorkingStructureAccounts.AddRange(natoBodyAccounts
                    .Where(natoBodyAccount => natoBodyAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(natoBodyAccount => new NatoWorkingStructureAccount(natoBodyAccount.natoBody, natoBodyAccount.groupAccount))
                    .ToList());

                // Select all the support staff
                natoWorkingStructureAccounts.AddRange(supportStaffAccounts
                    .Select(supportStaffAccount => new NatoWorkingStructureAccount(supportStaffAccount.supportStaff, supportStaffAccount.groupAccount))
                    .ToList());
            }
            else
            {
                User currentUser = GetCurrentUser();
                List<Account> currentAccounts = groupAccounts
                    .Where(account => account.GroupId == groupId && account.UserId == currentUser.Id)
                    .ToList();

                foreach (Account currentAccount in currentAccounts)
                {
                    var currentAdditionalAccountRoleAccounts = additionalAccountRoleAccounts
                        .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount.Id == currentAccount.Id);

                    if (currentAdditionalAccountRoleAccounts.Any())
                    {
                        // Select all additional account role accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(additionalAccountRoleAccounts
                            .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.additionalAccountRole.Id == currentAdditionalAccountRoleAccounts.First().additionalAccountRole.Id)
                            .Select(additionalAccountRoleAccount => new NatoWorkingStructureAccount(additionalAccountRoleAccount.additionalAccountRole, additionalAccountRoleAccount.groupAccount))
                            .ToList());
                    }

                    var currentNationAccounts = nationAccounts
                        .Where(nationAccount => nationAccount.groupAccount.Id == currentAccount.Id);

                    if (currentNationAccounts.Any())
                    {
                        // Select all nation accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(nationAccounts
                            .Where(nationAccount => nationAccount.nation.Id == currentNationAccounts.First().nation.Id)
                            .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                            .ToList());
                    }

                    var currentNatoBodyAccounts = natoBodyAccounts
                        .Where(natoBodyAccount => natoBodyAccount.groupAccount.Id == currentAccount.Id);

                    if (currentNatoBodyAccounts.Any())
                    {
                        // Select all nato body accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(natoBodyAccounts
                            .Where(natoBodyAccount => natoBodyAccount.natoBody.Id == currentNatoBodyAccounts.First().natoBody.Id)
                            .Select(natoBodyAccount => new NatoWorkingStructureAccount(natoBodyAccount.natoBody, natoBodyAccount.groupAccount))
                            .ToList());
                    }
                }
            }

            // If the configuration item is already assocuated with a custodian then make sure they appear in the list.
            if (configurationItemId != null)
            {
                ConfigurationItem configurationItem = _configurationItemService
                    .Get((int)configurationItemId);

                if (configurationItem != null &&
                    configurationItem.DocumentOwner != null &&
                    configurationItem.Custodian != null)
                {
                    if (!natoWorkingStructureAccounts
                        .Where(natoWorkingStructureAccount =>
                            natoWorkingStructureAccount.NatoWorkingStructure.Id == configurationItem.DocumentOwner.Id &&
                            natoWorkingStructureAccount.Account.Id == configurationItem.Custodian.Id)
                        .Any())
                    {
                        natoWorkingStructureAccounts.Add(new NatoWorkingStructureAccount(configurationItem.DocumentOwner, configurationItem.Custodian));
                    }
                }
            }

            // Create ordered list broken down by NATO Working Structure type, Name and Account
            NatoWorkingStructureType currentType = NatoWorkingStructureType.Unknown;
            int currentId = -1;

            List<SelectListItem> selectList = new List<SelectListItem>();

            foreach (NatoWorkingStructureAccount natoWorkingStructureAccount in natoWorkingStructureAccounts
                .OrderBy(nWSAccount => nWSAccount.Type)
                .ThenBy(nWSAccount => nWSAccount.NatoWorkingStructure.Name)
                .ThenBy(nWSAccount => nWSAccount.TitleNameAndCountry))
            {
                if (natoWorkingStructureAccount.Type != currentType)
                {
                    currentType = natoWorkingStructureAccount.Type;
                    currentId = -1;

                    selectList.Add(new SelectListItem() { Value = string.Empty, Text = $"<H>{natoWorkingStructureAccount.Type.ToString()}" });
                }

                if (natoWorkingStructureAccount.NatoWorkingStructure.Id != currentId)
                {
                    currentId = natoWorkingStructureAccount.NatoWorkingStructure.Id;

                    selectList.Add(new SelectListItem() { Value = string.Empty, Text = $"<S>{natoWorkingStructureAccount.NatoWorkingStructure.Name}" });
                }

                selectList.Add(new SelectListItem() { Value = $"{natoWorkingStructureAccount.NatoWorkingStructure.Id}|{natoWorkingStructureAccount.Account.Id}", Text = natoWorkingStructureAccount.TitleNameAndCountry });
            }

            return new SelectList(
                selectList,
                "Value",
                "Text");
        }

        /// <summary>
        /// Gets the select list to use for custodian drop-downs.
        /// </summary>
        /// <param name="groupId">The group id the custodians list must be generated for.</param>
        /// <param name="configurationItem">The current configuration item.</param>
        /// <returns>Populated select list.</returns>
        private SelectList NewGetCustodiansSelectList(ConfigurationItem configurationItem = null)
        {
            List<NatoWorkingStructureAccount> natoWorkingStructureAccounts = new List<NatoWorkingStructureAccount>();

            // Retrieve all accounts that are associated with the group
            IQueryable<Account> groupAccounts = _accountService
                .GetAll()
                .Where(account => account.GroupId == configurationItem.Group.Id)
                .OrderBy(account => account.User.FirstName)
                .ThenBy(account => account.User.LastName);

            // Retrieve all the accounts with the associated additional acount roles
            /*
            var additionalAccountRoleAccounts = _additionalAccountRoleService
                .GetAll()
                .Join(
                    groupAccounts,
                    additionalAccountRole => additionalAccountRole.Id,
                    groupAccount => groupAccount.AdditionalAccountRole.Id,
                    (additionalAccountRole, groupAccount) => new { additionalAccountRole, groupAccount })
                .ToList();
            */

            // Retrieve all the accounts with associated multinational organisations
            /*
            var multinationalOrganisationAccounts = _multinationalOrganisationService
                .GetAll()
                .OrderBy(multinationalOrganisation => multinationalOrganisation.Name)
                .Join(
                    groupAccounts,
                    multinationalOrganisation => multinationalOrganisation.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (multinationalOrganisation, groupAccount) => new { multinationalOrganisation, groupAccount })
                .ToList();
            */

            // Retrieve all the accounts with the associated nations
            var nationAccounts = _nationService
                .GetAll()
                .Where(nation => nation.Id == configurationItem.DocumentOwner.Id)
                .Join(
                    groupAccounts,
                    nation => nation.Id,
                    groupAccount => groupAccount.User.Nationality.Id,
                    (nation, groupAccount) => new { nation, groupAccount })
                .ToList();

            // Retrieve all the accounts with the associated NATO bodies
            var natoBodyAccounts = _natoBodyService
                .GetAll()
                .Where(natoBody => natoBody.Name == "Allied Command Operations" || natoBody.Name == "Allied Command Transformation")
                .OrderBy(natoBody => natoBody.Name)
                .Join(
                    groupAccounts,
                    natoBody => natoBody.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (natoBody, groupAccount) => new { natoBody, groupAccount })
                .ToList();

            // Retrieve all the accounts with associated support staff
            var supportStaffAccounts = _supportStaffService
                .GetAll()
                .Where(supportStaff => supportStaff.Name == "Data Link Support Staff")
                .Join(
                    groupAccounts,
                    supportStaff => supportStaff.Id,
                    groupAccount => groupAccount.User.AssociatedBody.Id,
                    (supportStaff, groupAccount) => new { supportStaff, groupAccount })
                .ToList();

            if (ShowAllConfigurationItems())
            {
                // Select all the HoDs associated with additional acount roles
                /*
                natoWorkingStructureAccounts.AddRange(additionalAccountRoleAccounts
                    .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(additionalAccountRoleAccount => new NatoWorkingStructureAccount(additionalAccountRoleAccount.additionalAccountRole, additionalAccountRoleAccount.groupAccount))
                    .ToList());
                */

                // Select all the multinational organisations
                /*
                natoWorkingStructureAccounts.AddRange(multinationalOrganisationAccounts
                    .Select(multinationalOrganisationAccount => new NatoWorkingStructureAccount(multinationalOrganisationAccount.multinationalOrganisation, multinationalOrganisationAccount.groupAccount))
                    .ToList());
                */

                // Select all the HoDs associated with nations
                natoWorkingStructureAccounts.AddRange(nationAccounts
                    //.Where(nationAccount => nationAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                    .ToList());

                // Select all the HoDs associated with NATO bodies
                natoWorkingStructureAccounts.AddRange(natoBodyAccounts
                    .Where(natoBodyAccount => natoBodyAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(natoBodyAccount => new NatoWorkingStructureAccount(natoBodyAccount.natoBody, natoBodyAccount.groupAccount))
                    .ToList());

                // Select all the support staff
                natoWorkingStructureAccounts.AddRange(supportStaffAccounts
                    .Select(supportStaffAccount => new NatoWorkingStructureAccount(supportStaffAccount.supportStaff, supportStaffAccount.groupAccount))
                    .ToList());
            }
            else
            {
                User currentUser = GetCurrentUser();
                List<Account> currentAccounts = groupAccounts
                    .Where(account => account.GroupId == configurationItem.Group.Id && account.UserId == currentUser.Id)
                    .ToList();

                foreach (Account currentAccount in currentAccounts)
                {
                    /*
                    var currentAdditionalAccountRoleAccounts = additionalAccountRoleAccounts
                        .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount.Id == currentAccount.Id);

                    if (currentAdditionalAccountRoleAccounts.Any())
                    {
                        // Select all additional account role accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(additionalAccountRoleAccounts
                            .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.additionalAccountRole.Id == currentAdditionalAccountRoleAccounts.First().additionalAccountRole.Id)
                            .Select(additionalAccountRoleAccount => new NatoWorkingStructureAccount(additionalAccountRoleAccount.additionalAccountRole, additionalAccountRoleAccount.groupAccount))
                            .ToList());
                    }
                    */

                    var currentNationAccounts = nationAccounts
                        .Where(nationAccount => nationAccount.groupAccount.Id == currentAccount.Id);

                    if (currentNationAccounts.Any())
                    {
                        // Select all nation accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(nationAccounts
                            .Where(nationAccount => nationAccount.nation.Id == currentNationAccounts.First().nation.Id)
                            .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                            .ToList());
                    }

                    var currentNatoBodyAccounts = natoBodyAccounts
                        .Where(natoBodyAccount => natoBodyAccount.groupAccount.Id == currentAccount.Id);

                    if (currentNatoBodyAccounts.Any())
                    {
                        // Select all nato body accounts associated with the current user
                        natoWorkingStructureAccounts.AddRange(natoBodyAccounts
                            .Where(natoBodyAccount => natoBodyAccount.natoBody.Id == currentNatoBodyAccounts.First().natoBody.Id)
                            .Select(natoBodyAccount => new NatoWorkingStructureAccount(natoBodyAccount.natoBody, natoBodyAccount.groupAccount))
                            .ToList());
                    }
                }
            }

            // If the configuration item is already assocuated with a custodian then make sure they appear in the list.
            if (configurationItem != null)
            {
                if (configurationItem.DocumentOwner != null &&
                    configurationItem.Custodian != null)
                {
                    if (!natoWorkingStructureAccounts
                        .Where(natoWorkingStructureAccount =>
                            natoWorkingStructureAccount.NatoWorkingStructure.Id == configurationItem.DocumentOwner.Id &&
                            natoWorkingStructureAccount.Account.Id == configurationItem.Custodian.Id)
                        .Any())
                    {
                        natoWorkingStructureAccounts.Add(new NatoWorkingStructureAccount(configurationItem.DocumentOwner, configurationItem.Custodian));
                    }
                }
            }

            // Create ordered list broken down by NATO Working Structure type, Name and Account
            NatoWorkingStructureType currentType = NatoWorkingStructureType.Unknown;
            int currentId = -1;

            List<SelectListItem> selectList = new List<SelectListItem>();

            foreach (NatoWorkingStructureAccount natoWorkingStructureAccount in natoWorkingStructureAccounts
                .OrderBy(nWSAccount => nWSAccount.Type)
                .ThenBy(nWSAccount => nWSAccount.NatoWorkingStructure.Name)
                .ThenBy(nWSAccount => nWSAccount.TitleNameAndCountry))
            {
                if (natoWorkingStructureAccount.Type != currentType)
                {
                    currentType = natoWorkingStructureAccount.Type;
                    currentId = -1;

                    selectList.Add(new SelectListItem() { Value = string.Empty, Text = $"<H>{natoWorkingStructureAccount.Type.ToString()}" });
                }

                if (natoWorkingStructureAccount.NatoWorkingStructure.Id != currentId)
                {
                    currentId = natoWorkingStructureAccount.NatoWorkingStructure.Id;

                    selectList.Add(new SelectListItem() { Value = string.Empty, Text = $"<S>{natoWorkingStructureAccount.NatoWorkingStructure.Name}" });
                }

                selectList.Add(new SelectListItem() { Value = $"{natoWorkingStructureAccount.NatoWorkingStructure.Id}|{natoWorkingStructureAccount.Account.Id}", Text = natoWorkingStructureAccount.TitleNameAndCountry });
            }

            return new SelectList(
                selectList,
                "Value",
                "Text");
        }

        private Nation FilterToNation(NatoWorkingStructure natoWorkingStructure)
        {
            var nations = _nationService
                .GetAll();

            if (nations
                .Where(nation => nation.Id == natoWorkingStructure.Id)
                .Any())
            {
                return (Nation)natoWorkingStructure;
            }
            else
            {
                return nations
                    .Where(nation => nation.ShortAbbreviation == "uk")
                    .FirstOrDefault();
            }
        }

        /// <summary>
        /// Works out if all configuration items should be shown to the current user or not.
        /// </summary>
        /// <returns>Boolean indicating if all configuration items should be shown.</returns>
        private bool ShowAllConfigurationItems()
        {
            User currentUser = GetCurrentUser();

            return currentUser.SuperUser || currentUser.Accounts.Any(a => a.Role == AccountRole.Administrator);
        }

        /// <summary>
        /// For the current user return a list of nato working structure ids that they are a head of delegation for.
        /// </summary>
        /// <param name="groupId">The group id we are checking within.</param>
        /// <returns>List of nato working strucutre ids.</returns>
        private List<int> GetCurrentUserHeadsOfDelegationNatoWorkingStructureIds(int groupId)
        {
            List<int> natoWorkingStructureIds = new List<int>();

            User currentUser = GetCurrentUser();

            // List of all head of delegation account the user is associated with.
            List<Account> accountHeadOfDelegations = _accountService
                .GetAll()
                .Where(account =>
                    account.GroupId == groupId &&
                    account.UserId == currentUser.Id &&
                    account.Role == AccountRole.HeadOfDelegation)
                .ToList();

            foreach (Account accountHeadOfDelegation in accountHeadOfDelegations)
            {
                int? additionalAccountRoleId = accountHeadOfDelegation.AdditionalAccountRole?.Id;

                if (additionalAccountRoleId != null)
                {
                    // For matching additional account roles add the nato working structure ids.
                    foreach (AdditionalAccountRole additionalAccountRole in _additionalAccountRoleService
                        .GetAll()
                        .Where(additionalAccountRole => additionalAccountRole.Id == additionalAccountRoleId))
                    {
                        natoWorkingStructureIds.Add(additionalAccountRole.Id);
                    }
                }

                int? associatedBodyId = accountHeadOfDelegation.User?.AssociatedBody?.Id;

                if (associatedBodyId != null)
                {
                    // For matching multinational organisations add the nato working structure ids.
                    foreach (MultinationalOrganisation multinationalOrganisation in _multinationalOrganisationService
                        .GetAll()
                        .Where(multinationalOrganisation => multinationalOrganisation.Id == associatedBodyId))
                    {
                        natoWorkingStructureIds.Add(multinationalOrganisation.Id);
                    }

                    // For matching nato bodies add the nato working structure ids.
                    foreach (NatoBody natoBody in _natoBodyService
                        .GetAll()
                        .Where(natoBody => natoBody.Id == associatedBodyId))
                    {
                        natoWorkingStructureIds.Add(natoBody.Id);
                    }

                    // For matching support staff add the nato working structure ids.
                    foreach (SupportStaff supportStaff in _supportStaffService
                        .GetAll()
                        .Where(supportStaff => supportStaff.Id == associatedBodyId))
                    {
                        natoWorkingStructureIds.Add(supportStaff.Id);
                    }
                }

                int? nationalityId = accountHeadOfDelegation.User?.Nationality?.Id;

                if (nationalityId != null)
                {
                    // For matching nations add the nato working structure ids.
                    foreach (Nation nation in _nationService
                        .GetAll()
                        .Where(nation => nation.Id == nationalityId))
                    {
                        natoWorkingStructureIds.Add(nation.Id);
                    }
                }
            }

            return natoWorkingStructureIds;
        }



        /// <summary>
        /// A shared function to build a configuration item list view model.
        /// </summary>
        /// <param name="groupId">Group id the configuration item list view model is for.</param>
        /// <param name="archived">If the model is for archived configuration items or not.</param>
        /// <returns>A configuration item list view model.</returns>
        private ConfigurationItemListViewModel BuildConfigurationItemListViewModel(int groupId, bool archived)
        {
            Group group = _groupService.Get(groupId);
            List<ConfigurationItem> configurationItems;

            if (archived)
            {
                configurationItems = _configurationItemService
                    .GetArchivedForGroup(group)
                    .ToList();
            }
            else
            {
                configurationItems = _configurationItemService
                    .GetActiveForGroup(group)
                    .ToList();
            }

            NatoRankTitle natoRankTitleMr = _natoRankTitleService
                .GetAll()
                .Where(natoRankTitle => natoRankTitle.Name == "Mr")
                .FirstOrDefault();

            foreach (ConfigurationItem configurationItem in configurationItems
                .Where(configurationItem => configurationItem.Custodian is null))
            {
                configurationItem.Custodian = new Account()
                {
                    User = new User()
                    {
                        FirstName = "Unknown",
                        Nationality = new Nation(configurationItem.DocumentOwner.Name)
                    }
                };
            }

            if (!ShowAllConfigurationItems())
            {
                List<int> natoWorkingStructureIds = GetCurrentUserHeadsOfDelegationNatoWorkingStructureIds(groupId);

                configurationItems = configurationItems
                    .Where(configurationItem => natoWorkingStructureIds.Contains(configurationItem.DocumentOwner.Id))
                    .ToList();
            }

            return new ConfigurationItemListViewModel(group, configurationItems
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = new NatoWorkingStructureAccount(
                        configurationItem.DocumentOwner,
                        configurationItem.Custodian),
                    Name = configurationItem.Name,
                    Sponsored = configurationItem.Sponsored,
                    ContainsProposed = configurationItem.Editions
                        .Where(edition =>
                            !edition.Archived &&
                            edition.Status == EditionStatus.Proposal)
                        .Any()
                }));
        }
    }
}
