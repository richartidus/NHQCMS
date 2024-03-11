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
        /// Service for interacting with <see cref="CommunityService"/> entities.
        /// </summary>
        private readonly ICommunityService _communityService;

        /// <summary>
        /// Service for interacting with <see cref="DocumentOwner"/> entities.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Service for interacting with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Service for interacting with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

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

        private List<User> NatoNations;

        private List<User> NatoBodies;

        private List<User> SStaff;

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

        private readonly IChangeProposalService _changeProposalService;

        private readonly IConfigurationItemEditionService _configurationItemEditionService;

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
        /// <param name="userService">Service for interacting with <see cref="User"/> entities.</param>
        /// <param name="natoAgencyService">Service for interacting with <see cref="NatoAgency"/> entities.</param>
        /// <param name="natoBodyService">Service for interacting with <see cref="NatoBody"/> entities.</param>
        /// <param name="supportStaffService">Service for interacting with <see cref="SupportStaff"/> entities.</param>
        /// <param name="natoRankTitleService">Service for interacting with <see cref="NatoRankTitle"/> entities.</param>
        /// <param name="communityService">Service for interacting with <see cref="Community"/> entities.</param>
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ConfigurationItemService configurationItemService,
            GroupService groupService,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            IAccountService accountService,
            IUserService userService,
            IAdditionalAccountRoleService additionalAccountRoleService,
            IMultinationalOrganisationService multinationalOrganisationService,
            INationService nationService,
            INatoAgencyService natoAgencyService,
            INatoBodyService natoBodyService,
            ISupportStaffService supportStaffService,
            INatoRankTitleService natoRankTitleService,
            IChangeProposalService changeProposalService,
            IConfigurationItemEditionService configurationItemEditionService,
            ICommunityService communityService)
            : base(logger, unitOfWork)
        {
            _configurationItemService = configurationItemService;
            _groupService = groupService;
            _documentOwnerService = documentOwnerService;
            _accountService = accountService;
            _userService = userService;
            _additionalAccountRoleService = additionalAccountRoleService;
            _multinationalOrganisationService = multinationalOrganisationService;
            _nationService = nationService;
            _natoAgencyService = natoAgencyService;
            _natoBodyService = natoBodyService;
            _supportStaffService = supportStaffService;
            _natoRankTitleService = natoRankTitleService;
            _communityService = communityService;
            _changeProposalService = changeProposalService;
            _configurationItemEditionService = configurationItemEditionService;
        }

        /// <summary>
        /// Returns view with list of configuration items for the group supplied.
        /// </summary>
        /// <param name="id">Id of the group to show configuration items for.</param>
        /// <returns>View showing active configuration items for a group.</returns>
        [HttpGet]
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Archive(int id)
        {
            var configurationItem = _configurationItemService.Get(id);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian,
                DocumentOwner = configurationItem.DocumentOwner,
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult Reinstate(int id)
        {
            var configurationItem = _configurationItemService.Get(id, true);

            return View(new ConfigurationItemArchiveViewModel
            {
                Id = configurationItem.Id,
                Abbreviation = configurationItem.Abbreviation,
                Custodian = configurationItem.Custodian,
                DocumentOwner = configurationItem.DocumentOwner,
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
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
        [RequireIsUserDLSSofGroupPermission(Permission.DLSSCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id")]
        public ActionResult New(int id)
        {
            return View("New", new ConfigurationItemNewViewModel
            {
                GroupId = id,
                Custodians = GetCustodiansSelectList(id),
                DocumentOwners = GetDocumentOwnersSelectList()
            });
        }

        /// <summary>
        /// Processes a request to create a new <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new item.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireIsUserDLSSofGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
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
        //[RequireIsUserHodOfGroupPermission(Permission.HeadOfDelegation, "id", ResolverIdSource.GroupId)]
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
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
                DocumentOwnerId = configurationItem.DocumentOwner == null ? 0 : configurationItem.DocumentOwner.Id,
                DocumentOwners = GetDocumentOwnersSelectList(configurationItem),
                DocumentOwnerName = GetDocumentOwner(configurationItem),
                CustodianId = configurationItem.Custodian == null ? 0 : configurationItem.Custodian.Id,
                Custodian = configurationItem.Custodian == null ? string.Empty : configurationItem.Custodian.DisplayName,
                CustodianName = configurationItem.Custodian == null ? string.Empty : GetCustodian(configurationItem),
                Custodians = GetCustodiansSelectList(configurationItem.Group.Id, configurationItem),
                Sponsored = configurationItem.Sponsored,
                CanUpdate = IsDLSS() || IsCustodian(configurationItem) || IsHoD(configurationItem.Group.Id, configurationItem)
            };


            return View("Update", vm);
        }

        private string GetDocumentOwner(ConfigurationItem configurationItem)
        {
            var documentOwner = string.Empty;
            if (configurationItem.DocumentOwner.Id != 0)
            {
                switch (configurationItem.DocumentOwner.Id)
                {
                    case 107:
                        documentOwner = configurationItem.DocumentOwner.Name;
                        break;
                    case 108:
                        documentOwner = configurationItem.DocumentOwner.Name;
                        break;
                    case 308:
                        documentOwner = configurationItem.DocumentOwner.Name;
                        break;
                    default:

                        documentOwner = _nationService.GetAll()
                            .Where(nation => nation.Id == configurationItem.DocumentOwner.Id)
                            .FirstOrDefault()
                            .Name;
                        break;
                }
            }

            return documentOwner;
        }

        private string GetCustodian(ConfigurationItem configurationItem)
        {

            if (configurationItem.Custodian != null && configurationItem.Custodian.Id != 0)
            {
                return _userService.GetAll()
                    .Where(u => u.Id == configurationItem.Custodian.Id)
                    .FirstOrDefault().DisplayName;
            } else
            {
                IQueryable<Account> groupAccounts = _accountService
                    .GetAll()
                    .Where(account => account.GroupId == configurationItem.Group.Id);

                var nationHoDAccounts = _nationService
                    .GetAll()
                    .Where(nation => nation.Id == configurationItem.DocumentOwner.Id)
                    .Join(
                        groupAccounts,
                        nation => nation.Id,
                        groupAccount => groupAccount.User.Nationality.Id,
                        (nation, groupAccount) => new { nation, groupAccount })
                    .ToList();

                return nationHoDAccounts
                    .Where(nationAccount => nationAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                    .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                    .FirstOrDefault().TitleNameAndCountry.ToString();
            }
        }

        private SelectList GetDocumentOwnersSelectList(ConfigurationItem configurationItem = null)
        {

            var communityNations = _communityService
                .GetAll()
                .Where(community => community.Abbreviation == "NATO")
                .FirstOrDefault()
                .Nations;

            var natoBodyAccounts = _natoBodyService
                 .GetAll()
                 .Where(natoBody => natoBody.Name == "Allied Command Operations" || natoBody.Name == "Allied Command Transformation")
                 .OrderBy(natoBody => natoBody.Name)
                 .ToList();

            // Retrieve all the accounts with associated support staff
            var supportStaffAccounts = _supportStaffService
                .GetAll()
                .Where(supportStaff => supportStaff.Name == "Data Link Support Staff")
                .OrderBy(supportStaff => supportStaff.Name)
                .ToList();

            List<SelectListItem> selectList = new List<SelectListItem>();

            foreach (var nation in communityNations)
            {

                selectList.Add(new SelectListItem() { Value = "nn|" + nation.Id.ToString(), Text = nation.Name, Selected = configurationItem != null && configurationItem.DocumentOwner.Id == nation.Id ? true : false });
            }

            foreach (var natoBody in natoBodyAccounts)
            {
                selectList.Add(new SelectListItem() { Value = "nb|" + natoBody.Id.ToString(), Text = natoBody.Name, Selected = configurationItem != null && configurationItem.DocumentOwner.Id == natoBody.Id ? true : false });
            }

            foreach (var staff in supportStaffAccounts)
            {
                selectList.Add(new SelectListItem() { Value = "ss|" + staff.Id.ToString(), Text = staff.Name, Selected = configurationItem != null && configurationItem.DocumentOwner.Id == staff.Id ? true : false });
            }

            if (configurationItem != null)
            {
                foreach (var item in selectList)
                {
                    if (item.Value == "nn|" + configurationItem.Id || item.Value == "nb|" + configurationItem.Id || item.Value == "ss|" + configurationItem.Id)
                    {
                        item.Selected = true;
                    }
                }
            }

            return new SelectList(
                selectList,
                "Value",
                "Text");
        }

        [HttpGet]
        public JsonResult CustodiansForDocumentOwner(string documentOwnerId)
        {
            var documentOwnerIdArray = documentOwnerId.Split('|');

            if (documentOwnerId != string.Empty)
            {
                documentOwnerId = documentOwnerIdArray[1];
            }

            List<SelectListItem> selectList = new List<SelectListItem>();

            switch (documentOwnerIdArray[0])
            {
                case "nn":
                    NatoNations = _userService.GetAll().Where(x => (x.Delegation == null ? x.Nationality.Id.ToString() : x.Delegation.Id.ToString()) == documentOwnerId).ToList();
                    selectList = FilterCustodians(NatoNations);
                    break;

                case "nb":
                    NatoBodies = _userService.GetAll().Where(x => x.AssociatedBody.Id.ToString() == documentOwnerId).ToList();

                    selectList = FilterCustodians(NatoBodies);
                    break;

                case "ss":
                    SStaff = _userService.GetAll().Where(x => x.AssociatedBody.Id.ToString() == documentOwnerId).ToList();
                    selectList = FilterCustodians(SStaff);
                    break;
            }

            return Json(selectList, JsonRequestBehavior.AllowGet);
        }

        private List<SelectListItem> FilterCustodians(List<User> users)
        {
            List<SelectListItem> selectList = new List<SelectListItem>();

            foreach (var user in users)
            {
                selectList.Add(new SelectListItem { Value = user.Id.ToString(), Text = user.DisplayName });
            }

            return selectList;
        }

        /// <summary>
        /// Processes a request to update an <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="viewModel">View model to update the <see cref="ConfigurationItem"/> with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar(nameof(ConfigurationItemUpdateViewModel.Id), ResolverIdSource.ConfigurationItemId)]
        public ActionResult Update(ConfigurationItemUpdateViewModel viewModel)
        {
            ConfigurationItem configurationItem = _configurationItemService.Get(viewModel.Id);

            viewModel.Custodians = GetCustodiansSelectList(viewModel.GroupId, configurationItem);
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
        /// A Baseline is a special case of ConfigurationItemEdition, with the CurrentBaseline field set to 1.
        /// There should only be one Baseline for each ConfigurationItemEdition.
        [HttpGet]
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult CreateNewBaseline(int id)
        {
            var configurationItem = _configurationItemService.Get(id);

            // Get all ConfigurationItemEditions.
            var baselines = _configurationItemEditionService.GetAll();

            // Select the Baseline for the configurationItem we're working on.
            var baseline = baselines.Where(b => (b.ConfigurationItem.Id == id) && b.CurrentBaseline).FirstOrDefault();

            BaselineChangeProposalsViewModel vm = new BaselineChangeProposalsViewModel();

            // Header properties
            vm.ConfigurationItemId = configurationItem.Id;
            vm.ConfigurationItemName = configurationItem.Name;
            vm.GroupId = configurationItem.Group.Id;

            if (baseline != null)
            {
                // We're editing an existing baseline.
                vm.EditionName = baseline.Name;

                // Get all changeProposals for the current ConfigurationItem.
                var changeProposals = _changeProposalService
                    .GetChangeProposalsForConfigurationItem(id)
                    .Where(cp => cp.CurrentSectionLetter() == "F" || cp.CurrentSectionLetter() == "G" || cp.CurrentSectionLetter() == "I")
                    .OrderBy(cp => cp.DocumentNumber);

                // Get the change proposals that are currently associated with the baseline/edition.
                var baselineChangeProposals = _changeProposalService.GetChangeProposalsForEdition(baseline.Id);

                // Get a list of associated change proposal IDs.
                IEnumerable<int> associatedBaselineChangeProposalIds = baselineChangeProposals.Select(x => x.Id);

                // Add a viewmodel for each change proposal, setting IsSelected where appropriate.
                foreach (var cp in changeProposals)
                {
                    EditionChangeProposalsItemViewModel item = new EditionChangeProposalsItemViewModel();

                    // Set the table row properties.
                    item.Id = cp.Id;
                    item.ChangeProposalNumber = cp.DocumentNumber;
                    item.ChangeProposalTitle = cp.Title;
                    item.Section = cp.CurrentSectionLetter();

                    item.IsSelected = (associatedBaselineChangeProposalIds.Contains(item.Id));

                    vm.ChangeProposals.Add(item);
                }
            }
            else
            {
                var changeProposals = GetChangeProposalCheckList(id);

                foreach(var cp in changeProposals)
                {
                    EditionChangeProposalsItemViewModel item = new EditionChangeProposalsItemViewModel();

                    // Set the table row properties.
                    item.Id = cp.Id;
                    item.ChangeProposalNumber = cp.ChangeProposalNumber;
                    item.ChangeProposalTitle = cp.Label;
                    item.Section = cp.DocumentSection;

                    vm.ChangeProposals.Add(item);
                }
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
        [RequireIsUserCustodianOrHoDOfGroupPermission(Permission.CustodianCanEditConfigurationItem, "id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.ConfigurationItemId)]
        public ActionResult CreateNewBaseline(BaselineChangeProposalsViewModel viewModel, string command)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }
            else
            {
                // Get list of change proposals that were checked in the UI.
                List<int> checkedChangeProposalIds = new List<int>();

                checkedChangeProposalIds = viewModel.ChangeProposals
                    .Where(changeProposal => changeProposal.IsSelected)
                    .Select(changeProposal => changeProposal.Id)
                    .ToList();

                // Get the ConfigurationItemEdition we are operating on - must be not archived and must have status=Proposal.
                ConfigurationItemEdition proposedConfigurationItemEdition = GetRepository<ConfigurationItemEdition>()
                    .UnderlyingDbSet()
                    .Where(configurationItemEdition =>
                        configurationItemEdition.ConfigurationItem.Id == viewModel.Id &&
                        !configurationItemEdition.Archived &&
                        configurationItemEdition.Status == EditionStatus.Proposal)
                    .FirstOrDefault();

                if (proposedConfigurationItemEdition is null)
                {
                    // ConfigurationItemEdition doesn't exist, create a new one.
                    ConfigurationItemEdition configurationItemEdition = new ConfigurationItemEdition(viewModel.EditionName)
                    {
                        ConfigurationItem = GetRepository<ConfigurationItem>()
                            .Get(viewModel.Id),
                        Status = EditionStatus.Proposal,
                        CurrentBaseline = true
                    };

                    GetRepository<ConfigurationItemEdition>()
                        .Save(configurationItemEdition);

                    proposedConfigurationItemEdition = configurationItemEdition;
                }
                else
                {
                    // It does exist, update the name.
                    proposedConfigurationItemEdition.Name = viewModel.EditionName;
                    proposedConfigurationItemEdition.CurrentBaseline = true;
                    GetRepository<ConfigurationItemEdition>()
                        .Save(proposedConfigurationItemEdition);
                }

                // Ensure there are no other ConfigurationItemEditions for the current ConfigurationItem which have CurrentBaseline set.
                var otherConfigurationItemEditions = _configurationItemEditionService.Get()
                    .Where(e => e.ConfigurationItem.Id == viewModel.Id && e.Id != proposedConfigurationItemEdition.Id && e.CurrentBaseline == true);

                foreach (var cie in otherConfigurationItemEditions)
                {
                    cie.CurrentBaseline = false;
                    GetRepository<ConfigurationItemEdition>()
                        .Save(cie);
                }


                // Set the EditionIncorporatedIn field for each checked change proposal to the ConfigurationItemEdition
                // we're working on.
                foreach (int checkedChangeProposalId in checkedChangeProposalIds)
                {
                    ChangeProposal changeProposal = GetRepository<ChangeProposal>()
                        .Get(checkedChangeProposalId);
                    changeProposal.EditionIncorporatedIn = proposedConfigurationItemEdition;
                    GetRepository<ChangeProposal>()
                        .Save(changeProposal);
                }

                // Get a list of ChangeProposals for the current ConfigurationItem which are NOT in the list
                // of checked ChangeProposals.
                List<ChangeProposal> changeProposals = GetRepository<ChangeProposal>()
                    .UnderlyingDbSet()
                    .Where(changeProposal =>
                        changeProposal.ConfigurationItem.Id == viewModel.Id &&
                        changeProposal.EditionIncorporatedIn.Id == proposedConfigurationItemEdition.Id &&
                        !checkedChangeProposalIds.Contains(changeProposal.Id))
                    .ToList();

                // On each ChangeProposal set the EditionIncorporatedIn field to null i.e. clear association.
                foreach (ChangeProposal changeProposal in changeProposals)
                {
                    changeProposal.EditionIncorporatedIn = null;
                    GetRepository<ChangeProposal>()
                        .Save(changeProposal);
                }

                // Get SectionI.
                Section sectionI = GetRepository<Section>()
                    .UnderlyingDbSet()
                    .Where(section =>
                        section.Name == "I")
                    .FirstOrDefault();

                // Add the movement history.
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

                // We set Status to Proposal above (line 440), why set it to None here?
                // proposedConfigurationItemEdition.Status = EditionStatus.None;
                GetRepository<ConfigurationItemEdition>()
                    .Save(proposedConfigurationItemEdition);

                return RedirectToAction("Index", new { id = viewModel.GroupId });
            }
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/>s to use for change proposal check list.
        /// </summary>
        /// <param name="configurationItemId">Id for <see cref="ConfigurationItem"/>.</param>
        /// <returns>Populated select list.</returns>
        private List<CheckableListTableChangeProposalExtensionViewModel> GetChangeProposalCheckList(int configurationItemId)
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

            List<string> sectionLetters = new List<string> { "F", "G", "I" };

            //var currentUser = GetCurrentUser();
            //if (currentUser.SuperUser || currentUser.IsNatoSupportStaff())
            //{
            //    sectionLetters.AddRange(new List<string> { "G", "I" });
            //}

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
        /// Gets the select list to use for custodian drop-downs.
        /// </summary>
        /// <param name="groupId">The group id the custodians list must be generated for.</param>
        /// <param name="configurationItem">The current configuration item.</param>
        /// <returns>Populated select list.</returns>
        private SelectList GetCustodiansSelectList(int groupId, ConfigurationItem configurationItem = null)
        {
            List<NatoWorkingStructureAccount> natoWorkingStructureAccounts = new List<NatoWorkingStructureAccount>();


            // Retrieve all accounts that are associated with the group
            IQueryable<Account> groupAccounts = _accountService
                .GetAll()
                .Where(account => account.GroupId == groupId)
                .OrderBy(account => account.User.FirstName)
                .ThenBy(account => account.User.LastName);

            if (configurationItem != null)
            {
                // Retrieve all the accounts with the associated nations
                var nationAccounts = _nationService
                    .GetAll()
                    .Where(nation => nation.Id == configurationItem.DocumentOwner.Id)
                    .OrderBy(nation => nation.Name)
                    .Join(
                        groupAccounts,
                        nation => nation.Id,
                        groupAccount => groupAccount.User.Delegation == null ? groupAccount.User.Nationality.Id : groupAccount.User.Delegation.Id,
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
                    .OrderBy(supportStaff => supportStaff.Name)
                    .Join(
                        groupAccounts,
                        supportStaff => supportStaff.Id,
                        groupAccount => groupAccount.User.AssociatedBody.Id,
                        (supportStaff, groupAccount) => new { supportStaff, groupAccount })
                    .ToList();

                if (ShowAllConfigurationItems())
                {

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
            }
            else
            {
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
                    .OrderBy(supportStaff => supportStaff.Name)
                    .Join(
                        groupAccounts,
                        supportStaff => supportStaff.Id,
                        groupAccount => groupAccount.User.AssociatedBody.Id,
                        (supportStaff, groupAccount) => new { supportStaff, groupAccount })
                    .ToList();

                if (ShowAllConfigurationItems())
                {
                    // Select all the Users associated with nations
                    natoWorkingStructureAccounts.AddRange(nationAccounts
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

                    // This query was using configurationItem.Group.Id as a criterion but configurationItem was null when creating
                    // CIs as a HoD, causing an exception. Have removed the criterion.
                    List<Account> currentAccounts = groupAccounts
                        .Where(account => account.UserId == currentUser.Id)
                        .ToList();

                    foreach (Account currentAccount in currentAccounts)
                    {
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
                }

                if (natoWorkingStructureAccount.NatoWorkingStructure.Id != currentId)
                {
                    currentId = natoWorkingStructureAccount.NatoWorkingStructure.Id;

                    selectList.Add(new SelectListItem() { Value = string.Empty, Text = $"<S>{natoWorkingStructureAccount.NatoWorkingStructure.Name}" });
                }

                selectList.Add(new SelectListItem() { Value = $"{natoWorkingStructureAccount.NatoWorkingStructure.Id}|{natoWorkingStructureAccount.Account.UserId}", Text = natoWorkingStructureAccount.TitleNameAndCountry });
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
                IQueryable<Account> groupAccounts = _accountService
                    .GetAll()
                    .Where(account => account.GroupId == groupId)
                    .OrderBy(account => account.User.FirstName)
                    .ThenBy(account => account.User.LastName);

                var nationHoDAccounts = _nationService
                    .GetAll()
                    .Where(nation => nation.Id == configurationItem.DocumentOwner.Id)
                    .OrderBy(nation => nation.Name)
                    .Join(
                        groupAccounts,
                        nation => nation.Id,
                        groupAccount => groupAccount.User.Nationality.Id,
                        (nation, groupAccount) => new { nation, groupAccount })
                    .ToList();

                //var defaultedHodAccount = nationHoDAccounts
                //    .Where(nationAccount => nationAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                //    .Select(nationAccount => new NatoWorkingStructureAccount(nationAccount.nation, nationAccount.groupAccount))
                //    .FirstOrDefault();

                new ConfigurationItemUpdateViewModel
                {
                    Id = configurationItem.Id,
                    GroupId = configurationItem.Group.Id,
                    Name = configurationItem.Name,
                    Abbreviation = configurationItem.Abbreviation,
                    DocumentOwnerId = configurationItem.DocumentOwner.Id,
                    CustodianId = configurationItem.Custodian == null ? 0 : configurationItem.Custodian.Id,
                    Custodians = GetCustodiansSelectList(configurationItem.Group.Id, configurationItem),
                    Sponsored = configurationItem.Sponsored,
                    CanUpdate = IsSuperUser() || IsDLSS() || IsCustodian(configurationItem) || IsHoD(configurationItem.Group.Id, configurationItem)
                };

                //configurationItem.Custodian = (defaultedHodAccount != null) ? defaultedHodAccount.Account.User : null;

                //var HoDUserDefault = new User();
                //try
                //{
                //    HoDUserDefault = _userService
                //    .GetAll()
                //    .Where(user => user.Id == defaultedHodAccount.Account.UserId)
                //    .FirstOrDefault();

                //    configurationItem.Custodian = HoDUserDefault;
                //}
                //catch
                //{
                //    configurationItem.Custodian = new User()
                //    {
                //        FirstName = "Unknown",
                //        Nationality = new Nation(configurationItem.DocumentOwner.Name)
                //    };
                //}
            }

            var configurationItemListViewModel = new ConfigurationItemListViewModel(GetCurrentUser(), group, configurationItems
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.Custodian,
                    DocumentOwner = configurationItem.DocumentOwner,
                    Name = configurationItem.Name,
                    Sponsored = configurationItem.Sponsored,
                    ContainsProposed = configurationItem.Editions
                        .Where(edition =>
                            !edition.Archived &&
                            edition.Status == EditionStatus.Proposal)
                        .Any(),
                    CanArchive = IsSuperUser() || IsDLSS() || IsCustodian(configurationItem) || IsHoD(groupId, configurationItem),
                    //CanCreateNewBaselines = IsSuperUser() || IsDLSS() || IsCustodian(configurationItem) || IsHoD(groupId, configurationItem),
                    CanCreateNewBaselines = IsCustodian(configurationItem),
                    CanUpdate = IsDLSS() || IsCustodian(configurationItem) || IsHoD(configurationItem.Group.Id, configurationItem),
                    //CanViewEditions = IsSuperUser() || IsDLSS() || IsCustodian(configurationItem) || IsHoD(groupId, configurationItem)
                    CanViewEditions = true
                }));

            return configurationItemListViewModel;
        }

        private bool IsDLSS()
        {
            User user = GetCurrentUser();
            return user.IsDLSS();
        }

        private bool IsSuperUser()
        {
            User user = GetCurrentUser();
            return user.SuperUser;
        }

        private bool IsCustodian(ConfigurationItem configurationItem)
        {
            if (configurationItem.Custodian != null)
            {
                return configurationItem.Custodian.Id == GetCurrentUser().Id ? true : false;
            }

            return false;
        }

        private bool IsHoD(int groupId, ConfigurationItem configurationItem)
        {
            List<int> natoWorkingStructureIds = GetCurrentUserHeadsOfDelegationNatoWorkingStructureIds(groupId);

            return natoWorkingStructureIds.Contains(configurationItem.DocumentOwner.Id);
        }
    }
}