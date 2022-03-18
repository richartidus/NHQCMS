using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;
using Nato.Cms.App.Web.Exceptions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.App.Web.Models.Groups;
using Nato.Cms.App.Web.Models.Groups.Participants;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using RegularExpressions = System.Text.RegularExpressions;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the group entity
    /// </summary>
    public class GroupController : CmsController
    {
        /// <summary>
        /// Service for working with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _documentCollaborationService;

        /// <summary>
        /// Service for working with <see cref="SupportStaff"/> entities.
        /// </summary>
        private readonly SupportStaffService _supportStaffService;

        /// <summary>
        /// Service for working with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Factory for generating work flows for an <see cref="IAccessRequestViewModel"/>.
        /// </summary>
        private readonly AccessRequestWorkflowFactory _accessRequestWorkflowFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupController"/> class.
        /// </summary>
        /// <param name="logger">Service for adding log entries.</param>
        /// <param name="unitOfWork">Repositories to use for data access.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="documentCollaborationService">Service for working with <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public GroupController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            ISharePointWebService sharePointWebService,
            IDocumentCollaborationService documentCollaborationService,
            PermissionChecker permissionChecker)
            : base(logger, unitOfWork)
        {
            _documentCollaborationService = documentCollaborationService ?? throw new ArgumentNullException(nameof(documentCollaborationService));
            _supportStaffService = new SupportStaffService(unitOfWork, sharePointWebService, permissionChecker);
            _groupService = new GroupService(unitOfWork);
            _accessRequestWorkflowFactory = new AccessRequestWorkflowFactory(unitOfWork, urlService, mailHandler);
        }

        /// <summary>
        /// Returns the view for activating a group.
        /// </summary>
        /// <returns>View for activating a group.</returns>
        [HttpGet]
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Activate()
        {
            var groups = GetRepository<Group>()
                .Get()
                .Where(group => group.HasActiveGroupManager() == false)
                .Select(group => new GroupItemViewModel
                {
                    Id = group.Id,
                    Name = group.Name
                });

            return View(groups);
        }

        /// <summary>
        /// Activates a group.
        /// </summary>
        /// <param name="id">Id of the <see cref="Group"/> to activate.</param>
        /// <returns>View containing errors, or the index page for available groups. </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Activate(int id)
        {
            var group = _groupService.GetActiveGroup(id);

            _groupService.ActivateGroup(GetCurrentUser(), group);

            return RedirectToAction("JoinList");
        }

        /// <summary>
        /// Returns the index view for the groups
        /// </summary>
        /// <returns>View with list of all groups.</returns>
        [HttpGet]
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Manage()
        {
            var groups = GetRepository<Group>().Get().Select(ConvertToViewModel);

            var viewModel = new GroupViewModel(groups)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Manage", viewModel);
        }

        /// <summary>
        /// Returns a view for creating a new Group
        /// </summary>
        /// <returns>Blank view</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = new GroupItemViewModel
            {
                AvailableParentGroups = GetAvailableParentsSelectList(),
                AvailableSupportStaffs = GetAvailableSupportStaffSelectList(null)
            };

            return View("New", viewModel);
        }

        /// <summary>
        /// Creates a new group based on model. If database insert is successful also creates SharePoint site.
        /// </summary>
        /// <param name="model">Model to create</param>
        /// <returns>View</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] GroupItemViewModel model)
        {
            ValidateAlgorithmAndPrefixChoice(model);

            var group = ConvertToDomainModel(model);
            model.AvailableParentGroups = GetAvailableParentsSelectList();
            model.AvailableSupportStaffs = GetAvailableSupportStaffSelectList(group.SupportStaff);

            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<Group>().BeginTransaction())
                {
                    try
                    {
                        GetRepository<Group>().Save(group);

                        SharePointAdmin.CreateGroupSite(
                            group.Name,
                            string.Format(
                                "Site for the {0} group within the NATO CMS application.",
                                group.Name));

                        transaction.Commit();
                        returnResult = RedirectToAction("Manage");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        var errorReference = Logger.LogUnhandledException(ex);

                        // TODO: Add handling of exceptions instead of catching all.
                        ModelState.AddModelError(
                            string.Empty,
                            "An unknown error occurred. If problems persist contact system support. Error reference: "
                            + errorReference);
                    }
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for updating the model
        /// </summary>
        /// <param name="id">Id of entity to update</param>
        /// <returns>View to update the model with</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var group = _groupService.GetActiveGroup(id);
                var viewModel = ConvertToViewModel(group);
                view = View("Update", viewModel);
            }
            catch (Exception)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates the model in the database
        /// </summary>
        /// <param name="model">View model to update from.</param>
        /// <returns>View depends on success</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireSuperUser]
        public ActionResult Update(GroupItemViewModel model)
        {
            ValidateAlgorithmAndPrefixChoice(model);
            ValidateGroupChoiceSelection(model);

            var group = _groupService.GetActiveGroup(model.Id);
            model.AvailableParentGroups = GetAvailableParentsSelectList();
            model.AvailableSupportStaffs = GetAvailableSupportStaffSelectList(group.SupportStaff);

            ActionResult view = View(model);

            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<Group>().BeginTransaction())
                {
                    try
                    {
                        UpdateGroupWithNewProperties(group, model);

                        if (model.ExistingName != group.Name)
                        {
                            SharePointAdmin.RenameGroupSite(
                                model.ExistingName,
                                group.Name,
                                string.Format(
                                    "Site for the {0} group within the NATO CMS application.",
                                    group.Name));
                        }

                        GetRepository<Group>().Save(group);
                        transaction.Commit();

                        view = RedirectToAction("Manage");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        var errorReference = Logger.LogUnhandledException(ex);

                        // TODO: Add handling of exceptions instead of catching all. On uncaught exceptions don't show user exception message.
                        ModelState.AddModelError(
                            string.Empty,
                            "An unknown error occurred. If problems persist contact system support. Error reference: "
                            + errorReference);
                    }
                }
            }

            return view;
        }

        /// <summary>
        /// Archives an existing <see cref="Group"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the entity to archive.</param>
        /// <returns>Confirmation view to archive entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedGroup = _groupService.GetActiveGroup(id);
            return View(ConvertToViewModel(unarchivedGroup));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(GroupItemViewModel model)
        {
            var group = _groupService.GetActiveGroup(model.Id);
            _groupService.Archive(group);

            return RedirectToAction("Manage");
        }

        /// <summary>
        /// Gets a list of all archived <see cref="Group"/>.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedGroups = _groupService
                .GetInactiveGroups()
                .Select(ConvertToViewModel);

            return View(archivedGroups);
        }

        /// <summary>
        /// Reinstate an existing <see cref="Group"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the entity to reinstate.</param>
        /// <returns>Confirmation view to reinstate.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedGroup = GetRepository<Group>().Get(id);
            return View(ConvertToViewModel(archivedGroup));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Group"/>.
        /// </summary>
        /// <param name="model">Details of the group to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(GroupItemViewModel model)
        {
            var group = GetRepository<Group>().Get(model.Id);
            _groupService.Archive(group, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Returns the landing page of a specific group
        /// </summary>
        /// <param name="id">Id of the group</param>
        /// <returns>Landing page of the group</returns>
        [RequireInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            HomeGroupModel homeModel;
            var homeGroupRepo = GetRepository<HomeGroupModel>();
            var group = _groupService.GetActiveGroup(id);
            var groupView = ConvertToViewModel(group);

            var currentUser = GetCurrentUser();
            groupView.CurrentUserIsManager = group.IsActiveWithRole(currentUser, AccountRole.GroupManager);

            homeModel = homeGroupRepo.Get(m => m.GroupId == id).FirstOrDefault();

            if (homeModel != null)
            {
                homeModel.WelcomeMessage = HomeViewHelper.ParseBBCode(homeModel.WelcomeMessage);
            }
            else
            {
                homeModel = HomeGroupModel.CreateInstance(group);
                homeGroupRepo.Save(homeModel);
            }

            var viewModel = HomeViewHelper.ConvertToViewModel(homeModel);
            viewModel.CollaborationsViewModel = GetCollaborationViewModel(group.Id);

            return View("Index", viewModel);
        }

        /// <summary>
        /// Returns a view for editing the landing page of a specific group
        /// </summary>
        /// <param name="groupid">Database ID of the <see cref="Group"/> being edited.</param>
        /// <returns>View to update landing page.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupid")]
        [GroupSideBar("groupId")]
        public ActionResult Edit(int groupid)
        {
            var homeGroupRepo = GetRepository<HomeGroupModel>();
            var domainModel = homeGroupRepo.Get(m => m.GroupId == groupid).FirstOrDefault();
            var viewModel = HomeViewHelper.ConvertToViewModel(domainModel);
            return View(viewModel);
        }

        /// <summary>
        /// Saves the model to the database
        /// </summary>
        /// <param name="model">Model to save to the database</param>
        /// <returns>View with updated model details</returns>
        [HttpPost]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupid")]
        public ActionResult Edit(HomeGroupViewModel model)
        {
            var homeGroupRepo = GetRepository<HomeGroupModel>();
            var homelinksRepo = GetRepository<HomeGroupLinkModel>();
            if (ModelState.IsValid)
            {
                var domainModel = model.ConvertToDomainModel();
                var regexPattern = @"(?i)javascript\:[a-z\d_]+\(\S*\)";

                foreach (var link in domainModel.QuickLinks)
                {
                    if (!string.IsNullOrWhiteSpace(link.DisplayText)
                        && !string.IsNullOrWhiteSpace(link.RedirectLink)
                        && Uri.IsWellFormedUriString(link.RedirectLink, UriKind.RelativeOrAbsolute)
                        && !RegularExpressions.Regex.IsMatch(link.RedirectLink, regexPattern))
                    {
                        homelinksRepo.Save(link);
                    }
                }

                homeGroupRepo.Save(domainModel);
            }

            return RedirectToAction("Index", new { id = model.GroupId });
        }

        /// <summary>
        /// Add a link to the <see cref="HomeGroupModel"/>.
        /// </summary>
        /// <param name="vm">The <see cref="HomeGroupLinkViewModel"/>.</param>
        /// <returns>View containing updated links.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupID")]
        public PartialViewResult AddLink(HomeGroupLinkViewModel vm)
        {
            var model = GetRepository<HomeGroupModel>().Get(m => m.GroupId == vm.GroupID.Value).First();
            if (ModelState.IsValid)
            {
                var regexPattern = @"(?i)javascript\:[a-z\d_]+\(\S*\)";

                if (!string.IsNullOrWhiteSpace(vm.DisplayText)
                    && !string.IsNullOrWhiteSpace(vm.RedirectLink)
                    && Uri.IsWellFormedUriString(vm.RedirectLink, UriKind.RelativeOrAbsolute)
                    && !RegularExpressions.Regex.IsMatch(vm.RedirectLink, regexPattern))
                {
                    var newLink = new HomeGroupLinkModel()
                    {
                        DisplayText = vm.DisplayText,
                        RedirectLink = vm.RedirectLink
                    };
                    model.QuickLinks.Add(newLink);
                    GetRepository<HomeGroupModel>().Save(model);
                }
            }

            var viewModel = HomeViewHelper.ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Remove a link from the <see cref="HomeGroupModel"/>.
        /// </summary>
        /// <param name="linkID">Database ID of the <see cref="HomeGroupLinkModel"/> to remove.</param>
        /// <param name="groupID">Database ID of the <see cref="Group"/>.</param>
        /// <returns>View containing updated links.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupID")]
        public PartialViewResult RemoveLink(int linkID, int? groupID)
        {
            GetRepository<HomeGroupLinkModel>().Delete(linkID);
            var domainModel = GetRepository<HomeGroupModel>().Get(m => m.GroupId == groupID).First();
            var viewModel = HomeViewHelper.ConvertToViewModel(domainModel);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Gets a list of the participants for the passed group.
        /// </summary>
        /// <param name="id">The ID of the group to get the participants for.</param>
        /// <returns>List of participants.</returns>
        [HttpGet]
        [RequireInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult Participants(int id)
        {
            var userAccount = GetRepository<Group>().Get(id).GetAccount(GetCurrentUser());
            var participants = new ParticipantsViewModel()
            {
                Users = GetParticipantsForGroup(id),
                GroupId = id,
                CanEditRoles = PermissionChecker.HasPermission(userAccount, Permission.GroupsManage)
            };

            TempData["AllowMoreUserDetails"] = AllowMoreUserDetails(id);

            return View("Participants", participants);
        }

        /// <summary>
        /// Shows a list of groups that the user can request to join.
        /// </summary>
        /// <returns>View containing all groups the user can join.</returns>
        [HttpGet]
        public ActionResult JoinList()
        {
            var currentUser = GetCurrentUser();

            // Where groups have an active manager
            var groupQuery = GetRepository<Group>().Get()
                .Where(group => group.Accounts.Any(account => account.Role == AccountRole.GroupManager));

            if (currentUser.Status != Statuses.NATO)
            {
                // Remove NHQC3S groups if the user is not of the NATO status.
                groupQuery = groupQuery.Where(group => group.GroupType != GroupType.NHQC3S);
            }

            var groupViewModels = groupQuery
                .Select(
                    group => new JoinGroupListViewModel
                    {
                        Id = group.Id,
                        Name = group.Name,
                        UserStatusInGroup =
                            GetAccountStatus(
                                group.Accounts.FirstOrDefault(account => account.User.Equals(currentUser)))
                    });

            var joinGroupViewModel = new JoinGroupViewModel(groupViewModels, GetCurrentUser());

            return View("JoinList", joinGroupViewModel);
        }

        /// <summary>
        /// Shows the join form for the passed group.
        /// </summary>
        /// <param name="id">The database ID of the group the user is requesting to join.</param>
        /// <returns>View containing form to request access to a group.</returns>
        [HttpGet]
        public ActionResult Join(int id)
        {
            var result = default(ActionResult);

            try
            {
                var group = _groupService.GetActiveGroup(id);

                if (group.GroupType == GroupType.NHQC3S && GetCurrentUser().Status != Statuses.NATO)
                {
                    throw new InvalidGroupJoinRequestException(
                             $"Access to Group {group.Name} can only be requested by NATO users.");
                }

                if (CurrentUserHasGroupAccount(group))
                {
                    throw new GroupAccountExistsException(
                        string.Format(
                            "Group {0} already contains an account for the current user.",
                            group.Name));
                }

                var viewModel = new RequestAccountViewModel
                {
                    GroupId = group.Id,
                    GroupName = group.Name,
                    UserTypes = GetUserTypesForRequest(group)
                };

                result = View("JoinRequest", viewModel);
            }
            catch (InvalidGroupJoinRequestException ex)
            {
                result = GetErrorAlertView("Cannot join group", ex.Message, string.Empty);
            }
            catch (EntityNotFoundException)
            {
                result = GetErrorAlertView("Group Not Found", "The requested group could not be found.", string.Empty);
            }
            catch (GroupAccountExistsException)
            {
                result = GetErrorAlertView(
                    "Group Account Exists",
                    "You already have an account for this group.",
                    string.Empty);
            }

            return result;
        }

        /// <summary>
        /// Processes a request to join a group.
        /// </summary>
        /// <param name="model">View model containing information regarding the access request.</param>
        /// <returns>The Join List view or a view containing error messages.</returns>
        [HttpPost]
        public ActionResult Join(RequestAccountViewModel model)
        {
            var result = default(ActionResult);

            if (!ModelState.IsValid)
            {
                var validModel = PopulateJoinGroupRequestViewModel(model);
                result = View("JoinRequest", validModel);
            }
            else
            {
                try
                {
                    var group = _groupService.GetActiveGroup(model.GroupId);

                    if (CurrentUserHasGroupAccount(group))
                    {
                        throw new GroupAccountExistsException(
                            $"Group {group.Name} already contains an account for the current user.");
                    }

                    if (group.GroupType == GroupType.NHQC3S && GetCurrentUser().Status != Statuses.NATO)
                    {
                        throw new InvalidGroupJoinRequestException(
                            $"Access to Group {group.Name} can only be requested by NATO users.");
                    }

                    var currentUser = GetCurrentUser();
                    ValidateUserType(GetCurrentUser(), group, model.UserType);

                    using (var transaction = UnitOfWork.GetRepository<User>().BeginTransaction())
                    {
                        try
                        {
                            var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(currentUser, group);
                            accessRequest.Reason = model.Reason;
                            accessRequest.UserType = model.UserType;

                            var workflow = _accessRequestWorkflowFactory.GetWorkflowFromAccessRequest(accessRequest);

                            workflow.CreateRequestForExistingUser(accessRequest, GetCurrentUser());

                            transaction.Commit();

                            result = RedirectToAction("JoinList");
                        }
                        catch (SmtpException exception)
                        {
                            transaction.Rollback();

                            Logger.Fatal(exception.Message);

                            result = GetErrorAlertView(
                                "Unable To Send Email",
                                "Unable to send email. If problems persist contact system support.",
                                string.Empty);
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                catch (EntityNotFoundException)
                {
                    result = GetErrorAlertView(
                        "Group Not Found",
                        "The requested group could not be found.",
                        string.Empty);
                }
                catch (InvalidGroupJoinRequestException ex)
                {
                    result = GetErrorAlertView(
                        "Cannot join group",
                        ex.Message,
                        string.Empty);
                }
                catch (GroupAccountExistsException)
                {
                    result = GetErrorAlertView(
                        "Group Account Exists",
                        "You already have an account for this group.",
                        string.Empty);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the users account status.
        /// </summary>
        /// <param name="account">The account to get the status from.</param>
        /// <returns>Account status if the user has an account, null otherwise.</returns>
        private AccountStatus? GetAccountStatus(Account account)
        {
            AccountStatus? status = null;

            if (account != null)
            {
                status = account.Status;
            }

            return status;
        }

        /// <summary>
        /// Retrieves the correct user types within a select list for an access request.
        /// </summary>
        /// <param name="targetGroup">Group that the user is requesting access to.</param>
        /// <returns>Select list containing the correct user types within a select list for an access request.</returns>
        private SelectList GetUserTypesForRequest(Group targetGroup)
        {
            var allowedRolesBuilder = new AllowedRolesBuilder(UnitOfWork);

            var allowedRoles = allowedRolesBuilder
                .SetAccessRequest(AccessRequest.CreateAccessRequestForExistingUser(GetCurrentUser(), targetGroup))
                .Build();

            return WebEnumHelper.GetSelectListFromEnumList(allowedRoles);
        }

        /// <summary>
        /// Return the correct user type for an access request, depending on whether a group has users of a specified nation.
        /// </summary>
        /// <param name="user">The user to validate the type against.</param>
        /// <param name="targetGroup">The group the user is attempting to join.</param>
        /// <param name="requestedRole">The role the user is requesting.</param>
        /// <exception cref="InvalidRoleException">Thrown if role is invalid.</exception>
        private void ValidateUserType(User user, Group targetGroup, AccountRole requestedRole)
        {
            var allowedRolesBuilder = new AllowedRolesBuilder(UnitOfWork);

            var allowedRoles = allowedRolesBuilder
                .SetAccessRequest(AccessRequest.CreateAccessRequestForExistingUser(user, targetGroup))
                .Build();

            if (!allowedRoles.Contains(requestedRole))
            {
                throw new InvalidRoleException($"Role {requestedRole} is not valid.");
            }

            if (user.Status != Statuses.NATO &&
                targetGroup.Name == "NHQC3S")
            {
                throw new InvalidOperationException("Cannot join NHQC3S as a Non-NATO user.");
            }
        }

        /// <summary>
        /// Adds parents available for selection to the view bag
        /// </summary>
        /// <returns><see cref="SelectList"/> of available parent groups.</returns>
        private IEnumerable<SelectListItem> GetAvailableParentsSelectList()
        {
            var parentListItems = GetRepository<Group>()
                .Get()
                .Select(supportStaff => new SelectListItem
                {
                    Value = supportStaff.Id.ToString(),
                    Text = supportStaff.Name
                });

            return parentListItems;
        }

        /// <summary>
        /// Adds support groups to the view bag for use in select lists.
        /// Only shows support staff that have groups assigned.
        /// </summary>
        /// <param name="currentSupportStaff">Support Staff to add and select by default.</param>
        /// <returns><see cref="SelectList"/> of <see cref="SupportStaff"/>.</returns>
        private IEnumerable<SelectListItem> GetAvailableSupportStaffSelectList(SupportStaff currentSupportStaff)
        {
            var supportStaffListItems = _supportStaffService
                .GetSupportStaffWithoutGroups()
                .Select(supportStaff => new SelectListItem
                {
                    Value = supportStaff.Id.ToString(),
                    Text = supportStaff.Name
                })
                .ToList();

            if (currentSupportStaff != null
                && supportStaffListItems.All(supportStaff => supportStaff.Value != currentSupportStaff.Id.ToString()))
            {
                supportStaffListItems.Add(new SelectListItem
                {
                    Value = currentSupportStaff.Id.ToString(),
                    Text = currentSupportStaff.Name,
                    Selected = true
                });
            }

            return supportStaffListItems;
        }

        /// <summary>
        /// Checks to see if the current user has an account within the passed group.
        /// </summary>
        /// <param name="group">The group to check if the user has an account in.</param>
        /// <returns>True if the user has an account in the passed group, false otherwise.</returns>
        private bool CurrentUserHasGroupAccount(Group group)
        {
            var currentUser = GetCurrentUser();

            return group.Accounts.Any(account => account.User.Equals(currentUser));
        }

        /// <summary>
        /// Fills in the properties on the JoinGroupRequestViewModel.
        /// </summary>
        /// <param name="model">The model to be populated.</param>
        /// <returns>Populated view model.</returns>
        private RequestAccountViewModel PopulateJoinGroupRequestViewModel(RequestAccountViewModel model)
        {
            var group = GetRepository<Group>().Get(model.GroupId);

            model.GroupName = group.Name;
            model.UserTypes = GetUserTypesForRequest(group);

            return model;
        }

        /// <summary>
        /// Gets a view result containing an error with the passed details.
        /// </summary>
        /// <param name="title">The title to display on the error view.</param>
        /// <param name="message">The message to display on the error view.</param>
        /// <param name="description">The description to display on the error view.</param>
        /// <returns>ViewResult containing the error page.</returns>
        private ViewResult GetErrorAlertView(string title, string message, string description)
        {
            var error = new ErrorAlertView
            {
                Title = title,
                Message = message,
                Description = description
            };

            return error.ErrorViewResult;
        }

        /// <summary>
        /// Updates the group properties with values from model
        /// </summary>
        /// <param name="group">Group to update</param>
        /// <param name="model">Model containing updated values</param>
        private void UpdateGroupWithNewProperties(Group group, GroupItemViewModel model)
        {
            group.GroupType = model.GroupType.Value;
            group.DocumentPrefix = model.DocumentPrefix ?? string.Empty;
            group.Name = model.Name;
            if (model.ParentId != null)
            {
                group.Parent = GetRepository<Group>().Get(model.ParentId.Value);
            }
            else
            {
                group.Parent = null;
            }

            group.FullName = model.FullName != string.Empty ? model.FullName : null;

            var supportStaff = GetRepository<SupportStaff>().Get(model.SupportStaffId);

            group.SupportStaff = supportStaff;
        }

        /// <summary>
        /// Validates the users choice of algorithm for document number generation. Adds error to the model state
        /// </summary>
        /// <param name="model">View model to validate.</param>
        /// <remarks>Currently only CaT and User Supplied are currently supported</remarks>
        private void ValidateAlgorithmAndPrefixChoice(GroupItemViewModel model)
        {
            if (model.GroupType != GroupType.NHQC3S && string.IsNullOrEmpty(model.DocumentPrefix))
            {
                AddErrorToModelState<GroupItemViewModel>(
                    m => m.DocumentPrefix,
                    "Only groups with no group type can have no document prefix.");
            }

            var targetGroup = GetRepository<Group>().Get().SingleOrDefault(group => group.Id == model.Id);
            var targetSupportStaff = GetRepository<SupportStaff>().Get(model.SupportStaffId);
            if (!_supportStaffService.SupportStaffIsAssignedToGroup(targetGroup, targetSupportStaff)
                && !_supportStaffService.GetSupportStaffWithoutGroups().Any(supportStaff => supportStaff.Id == model.SupportStaffId))
            {
                ModelState.AddModelError(
                    nameof(model.SupportStaffId),
                    "Cannot select a Support Staff that has an associated group.");
            }
        }

        /// <summary>
        /// Checks that the group type selected by the user is valid
        /// </summary>
        /// <param name="model">Model to check</param>
        private void ValidateGroupChoiceSelection(GroupItemViewModel model)
        {
            var currentModelType = GetRepository<Group>().Get(model.Id).GroupType;
            if (model.GroupType != currentModelType)
            {
                if (model.GroupType == GroupType.CATLevel)
                {
                    AddErrorToModelState<GroupItemViewModel, GroupType?>(
                        m => m.GroupType,
                        "System does not support conversion to Capability Team");
                }

                if (currentModelType == GroupType.CATLevel)
                {
                    AddErrorToModelState<GroupItemViewModel, GroupType?>(
                        m => m.GroupType,
                        "System does not support conversion from Capability Team to another type");
                }
            }
        }

        /// <summary>
        /// Converts a group domain object into a group view model
        /// </summary>
        /// <param name="group">Group to change</param>
        /// <returns>View model for group.</returns>
        private GroupItemViewModel ConvertToViewModel(Group group)
        {
            var viewGroup = new GroupItemViewModel
            {
                Id = group.Id,
                Name = group.Name,
                ParentId = group.Parent != null ? (int?)group.Parent.Id : null,
                ParentName = group.Parent != null ? group.Parent.Name : string.Empty,
                DocumentPrefix = @group.DocumentPrefix ?? string.Empty,
                GroupType = group.GroupType,
                ExistingName = group.Name,
                SupportStaffName = group.SupportStaff.Name,
                SupportStaffId = group.SupportStaff.Id,
                FullName = group.FullName ?? string.Empty,
                AvailableParentGroups = GetAvailableParentsSelectList(),
                AvailableSupportStaffs = GetAvailableSupportStaffSelectList(group.SupportStaff)
            };

            return viewGroup;
        }

        /// <summary>
        /// Converts from the group view model to the domain model
        /// </summary>
        /// <param name="viewModel">View model to convert</param>
        /// <returns>Convert domain object</returns>
        private Group ConvertToDomainModel(GroupItemViewModel viewModel)
        {
            var group = ConstructGroupObject(viewModel);

            if (viewModel.ParentId != null)
            {
                group.Parent = GetRepository<Group>().Get(viewModel.ParentId.Value);
            }

            var supportStaff = GetRepository<SupportStaff>().Get(viewModel.SupportStaffId);

            group.FullName = viewModel.FullName != string.Empty ? viewModel.FullName : null;
            group.SupportStaff = supportStaff;

            return group;
        }

        /// <summary>
        /// Creates the group object from the view model data
        /// </summary>
        /// <param name="viewModel">View model with data</param>
        /// <returns>Constructed group</returns>
        private Group ConstructGroupObject(GroupItemViewModel viewModel)
        {
            return new Group(viewModel.Name, viewModel.Id)
            {
                GroupType = viewModel.GroupType.Value,
                DocumentPrefix = viewModel.DocumentPrefix ?? string.Empty
            };
        }

        /// <summary>
        /// Determines if the current user should be able to view more details for a user from the participants list.
        /// </summary>
        /// <param name="groupId">ID of the group the participants list is for.</param>
        /// <returns>True if the current user can view more details, false otherwise.</returns>
        private bool AllowMoreUserDetails(int groupId)
        {
            var moreUserDetailsAllowed = false;
            var currentUser = GetCurrentUser();

            if (currentUser.SuperUser || GetUserRoleInGroup(currentUser, groupId) == AccountRole.GroupManager)
            {
                moreUserDetailsAllowed = true;
            }

            return moreUserDetailsAllowed;
        }

        /// <summary>
        /// Gets the passed users role within the passed group.
        /// </summary>
        /// <param name="user">The user to check the role of.</param>
        /// <param name="groupId">Database ID of the group the role is for.</param>
        /// <returns>The users role within the group.</returns>
        private AccountRole GetUserRoleInGroup(User user, int groupId)
        {
            var roleInGroup = GetRepository<Account>().Get(
                account =>
                    account.User.Id == user.Id
                    && account.Status == AccountStatus.Activated
                    && account.Group.Id == groupId).Select(account => account.Role).First();

            return roleInGroup;
        }

        /// <summary>
        /// Gets a list of active participants for the passed group.
        /// </summary>
        /// <param name="groupId">The ID of the group to get the participants for.</param>
        /// <returns>List of ParticipantViewModel.</returns>
        private IEnumerable<ParticipantsUserViewModel> GetParticipantsForGroup(int groupId)
        {
            var accounts = GetRepository<Account>().Get()
                .Where(account =>
                    account.Group.Id == groupId
                    && account.Status == AccountStatus.Activated)
                .OrderBy(account => account.User.LastName);

            ViewBag.GroupName = GetRepository<Group>().Get(groupId).Name;
            return accounts.Select(account => new ParticipantsUserViewModel(account));
        }

        /// <summary>
        /// Generate the Collaborations View Model
        /// </summary>
        /// <param name="groupId">The ID of the group to get the participants for.</param>
        /// <returns>View Model containing the documents as an originator and a collaborator</returns>
        private MyCollaborationViewModel GetCollaborationViewModel(int groupId)
        {
            var user = GetCurrentUser();
            var group = _groupService.Get(groupId);

            var documentsAsCollaborator = _documentCollaborationService.GetActiveForUserAsCollaboratorGroup(user, group).ToList();
            var documentsAsOriginator = _documentCollaborationService.GetActiveForUserAsOriginatorGroup(user, group).ToList();

            return new MyCollaborationViewModel
            {
                DocumentsAsCollaborators = documentsAsCollaborator,
                DocumentsAsOriginators = documentsAsOriginator,
                UsersEmail = GetCurrentUser().Email,
                GroupName = group.Name
            };
        }
    }
}
