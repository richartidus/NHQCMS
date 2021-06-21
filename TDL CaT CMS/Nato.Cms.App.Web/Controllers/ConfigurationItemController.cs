using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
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
        /// Initializes a new instance of the <see cref="ConfigurationItemController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="configurationItemService">Service for interacting with <see cref="ConfigurationItem"/> entities.</param>
        /// <param name="groupService">Service for interacting with <see cref="Group"/> entities.</param>
        /// <param name="documentOwnerService">Service for interacting with <see cref="DocumentOwner"/> entities.</param>
        /// <param name="accountService">Service for interacting with <see cref="Account"/> entities.</param>
        public ConfigurationItemController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ConfigurationItemService configurationItemService,
            GroupService groupService,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            IAccountService accountService)
            : base(logger, unitOfWork)
        {
            _configurationItemService = configurationItemService;
            _groupService = groupService;
            _documentOwnerService = documentOwnerService;
            _accountService = accountService;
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
                .GetActiveForGroup(group);

            if (!ShowAllConfigurationItems())
            {
                User currentUser = GetCurrentUser();

                configurationItems = configurationItems
                    .Where(ci => ci.CustodianNation.Id == currentUser.Nationality.Id);
            }

            return View("Index", new ConfigurationItemListViewModel(group, configurationItems
                .ToList()
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.CustodianUser == null ? string.Empty : $"{configurationItem.CustodianUser.Nationality.Name} - {configurationItem.CustodianUser.FullName}",
                    Name = configurationItem.Name,
                    Sponsored = configurationItem.Sponsored
                })));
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
                .ToList()
                .Select(configurationItem => new ConfigurationItemViewModel
                {
                    Id = configurationItem.Id,
                    Abbreviation = configurationItem.Abbreviation,
                    Custodian = configurationItem.CustodianUser == null ? string.Empty : $"{configurationItem.CustodianUser.Nationality.Name} - {configurationItem.CustodianUser.FullName}",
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
                Custodian = configurationItem.CustodianUser.FullName,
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
                Custodian = configurationItem.CustodianUser.FullName,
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
            return View("Update", new ConfigurationItemUpdateViewModel
            {
                Id = configurationItem.Id,
                GroupId = configurationItem.Group.Id,
                Name = configurationItem.Name,
                Abbreviation = configurationItem.Abbreviation,
                CustodianId = configurationItem.CustodianUser == null ? -1 : configurationItem.CustodianUser.Id,
                Custodians = GetCustodiansSelectList(configurationItem.Group.Id, configurationItem.CustodianUser),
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
            var domainModelToUpdate = _configurationItemService.Get(viewModel.Id);

            viewModel.Custodians = GetCustodiansSelectList(viewModel.GroupId, domainModelToUpdate.CustodianUser);
            ActionResult result = View("Update", viewModel);

            if (ModelState.IsValid)
            {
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
        /// Gets the select list to use for custodian drop-downs.
        /// </summary>
        /// <param name="groupId">Group Id of the custodians we are interested in returning.</param>
        /// <param name="existingUser">The User who is already allocated to the Configuration Item (if exists).</param>
        /// <returns>Populated select list.</returns>
        private SelectList GetCustodiansSelectList(int groupId, User existingUser = null)
        {
            IQueryable<Account> users = _accountService.GetAll();

            if (ShowAllConfigurationItems())
            {
                if (existingUser == null)
                {
                    users = users
                        .Where(a => a.GroupId == groupId && a.Role == AccountRole.HeadOfDelegation);
                }
                else
                {
                    users = users
                        .Where(a => (a.GroupId == groupId && a.Role == AccountRole.HeadOfDelegation) || a.User.Id == existingUser.Id);
                }
            }
            else
            {
                User currentUser = GetCurrentUser();

                users = users
                    .Where(a => a.GroupId == groupId && a.User.Nationality.Id == currentUser.Nationality.Id);
            }

            List<User> filteredUsers = users
                .Select(a => a.User)
                .DistinctBy(u => u.FullName)
                .OrderBy(u => u.Nationality.Name)
                .ThenBy(u => u.FullName)
                .ToList();

            List<SelectListItem> returnSelectListItems = new List<SelectListItem>();

            int currentNationalityId = -1;

            foreach (User user in filteredUsers)
            {
                if (currentNationalityId != user.Nationality.Id)
                {
                    currentNationalityId = user.Nationality.Id;

                    returnSelectListItems.Add(new SelectListItem { Value = string.Empty, Text = user.Nationality.Name });
                }

                returnSelectListItems.Add(new SelectListItem { Value = user.Id.ToString(), Text = $"- {user.FullName}" });
            }

            return new SelectList(
                returnSelectListItems,
                "Value",
                "Text");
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
    }
}
