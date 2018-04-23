using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.App.Web.Models.Groups.AdditionalRoles;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for the interaction with additional roles for a <see cref="Group"/>.
    /// </summary>
    public class AdditionalAccountRoleController : CmsController
    {
        /// <summary>
        /// Builder for constructing a <see cref="AdditionalRolesViewModel"/>.
        /// </summary>
        private readonly AdditionalRolesViewModelBuilder _indexViewModelBuilder;

        /// <summary>
        /// Builder for constructing a <see cref="UpdateAdditionalRoleSingleUserViewModel"/>.
        /// </summary>
        private readonly UpdateAdditionalRoleSingleUserViewModelBuilder _updateSingleUserViewModelBuilder;

        /// <summary>
        /// Builder for constructing a <see cref="UpdateAdditionalRoleMultipleUserViewModel"/>.
        /// </summary>
        private readonly UpdateAdditionalRoleMultipleUserViewModelBuilder _updateMultipleUserViewModelBuilder;

        /// <summary>
        /// Service for additional role interaction for a <see cref="Group"/>.
        /// </summary>
        private readonly IAdditionalAccountRoleService _roleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalAccountRoleController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="urlService">Service for interacting with Urls.</param>
        /// <param name="additionalAccountRoleService">Service for interacting with Users.</param>
        public AdditionalAccountRoleController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IAdditionalAccountRoleService additionalAccountRoleService)
            : base(logger, unitOfWork)
        {
            _indexViewModelBuilder = new AdditionalRolesViewModelBuilder(additionalAccountRoleService);
            _updateMultipleUserViewModelBuilder = new UpdateAdditionalRoleMultipleUserViewModelBuilder(urlService);
            _updateSingleUserViewModelBuilder = new UpdateAdditionalRoleSingleUserViewModelBuilder();
            _roleService = additionalAccountRoleService;
        }

        /// <summary>
        /// Retrieves the view for managing roles within a <see cref="Group"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Group"/> to manage roles for.</param>
        /// <returns>View for managing the roles within a <see cref="Group"/>.</returns>
        [HttpGet]
        [GroupSideBar("id")]
        [RequireInGroupWithPermission(Permission.GroupsManage, "id", ResolverIdSource.GroupId)]
        public ActionResult AdditionalRoles(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var viewModel = _indexViewModelBuilder.WithGroup(group).Build();

            return View("Index", viewModel);
        }

        /// <summary>
        /// Retrieves the modal for modifying a <see cref="AdditionalAccountRole"/>'s association.
        /// </summary>
        /// <param name="groupId">Id of the <see cref="Group"/> that the <see cref="AdditionalAccountRole"/> is associated to.</param>
        /// <param name="additionalRole">Requested <see cref="AdditionalRole"/> that has been requested for the view modal.</param>
        /// <returns>View for updating a <see cref="AdditionalAccountRole"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupId", ResolverIdSource.GroupId)]
        public PartialViewResult UpdateAdditionalRoleSingleUserModal(int groupId, AdditionalRole additionalRole)
        {
            var group = GetRepository<Group>().Get(groupId);
            var role = _roleService.GetRole(additionalRole);
            var viewModel = _updateSingleUserViewModelBuilder.WithGroup(group).WithAdditionalRole(role).Build();

            return PartialView("_UpdateAdditionalRoleSingleUserModal", viewModel);
        }

        /// <summary>
        /// Save the provided <see cref="User"/> to the <see cref="AdditionalAccountRole"/>.
        /// </summary>
        /// <param name="roleViewModel">The view model containing the role to save.</param>
        /// <returns>Result showing the success of the operation.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.GroupsManage, nameof(UpdateAdditionalRoleSingleUserViewModel.GroupId))]
        public ActionResult SaveSingleUserRole(UpdateAdditionalRoleSingleUserViewModel roleViewModel)
        {
            var result = default(ActionResult);
            var group = GetRepository<Group>().Get(roleViewModel.GroupId);
            var user = roleViewModel.SelectedUserId.HasValue
                ? GetRepository<User>().Get(roleViewModel.SelectedUserId.Value)
                : null;

            try
            {
                _roleService.UpdateRoleForUser(roleViewModel.Role, group, user);
                result = new EmptyResult();
                TempData["Message"] = new ProcessViewModelMessage(MessageType.Success,
                    $"Role {EnumHelper.GetValueDisplayName<AdditionalRole>(roleViewModel.Role)} updated successfully.");
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var additionalRole = _roleService.GetRole(roleViewModel.Role);
                var viewModel = _updateSingleUserViewModelBuilder
                    .WithGroup(group)
                    .WithAdditionalRole(additionalRole)
                    .Build();

                result = PartialView("_UpdateAdditionalRoleSingleUserModal", viewModel);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Retrieves the modal for modifying a <see cref="AdditionalAccountRole"/>.
        /// </summary>
        /// <param name="groupId">Id of the <see cref="Group"/> that the <see cref="AdditionalAccountRole"/> is associated to.</param>
        /// <param name="additionalRole">Requested <see cref="AdditionalRole"/> that has been requested for the view modal.</param>
        /// <returns>View for updating a <see cref="AdditionalAccountRole"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupId")]
        public PartialViewResult UpdateAdditionalRoleMultipleUserModal(int groupId, AdditionalRole additionalRole)
        {
            var group = GetRepository<Group>().Get(groupId);
            var role = _roleService.GetRole(additionalRole);
            var viewModel = _updateMultipleUserViewModelBuilder.WithGroup(group).WithAdditionalRole(role).Build();

            return PartialView("_UpdateAdditionalRoleMultipleUserModal", viewModel);
        }

        /// <summary>
        /// Save the provided <see cref="AdditionalAccountRole"/>, with multiple users assigned.
        /// </summary>
        /// <param name="roleViewModel">The view model containing the roles to save.</param>
        /// <returns>Result showing the success of the operation.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.GroupsManage, nameof(UpdateAdditionalRoleMultipleUserViewModel.GroupId))]
        public ActionResult SaveMultipleUserRole(UpdateAdditionalRoleMultipleUserViewModel roleViewModel)
        {
            var result = default(ActionResult);
            var group = GetRepository<Group>().Get(roleViewModel.GroupId);
            var selectedUsers = roleViewModel.IncludedUsers.SelectedUsers.Select(user => GetRepository<User>().Get(user.Id));

            try
            {
                _roleService.UpdateRoleForUsers(roleViewModel.Role, group, selectedUsers);
                result = new EmptyResult();
                TempData["Message"] = new ProcessViewModelMessage(MessageType.Success,
                    $"Role {EnumHelper.GetValueDisplayName<AdditionalRole>(roleViewModel.Role)} updated successfully.");
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var role = _roleService.GetRole(roleViewModel.Role);
                var viewModel = _updateMultipleUserViewModelBuilder
                    .WithGroup(group)
                    .WithAdditionalRole(role)
                    .Build();

                result = PartialView("_UpdateAdditionalRoleMultipleUserModal", viewModel);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Retrieves the included user row for a multiple user selection.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> the user has been selected for.</param>
        /// <param name="id">The Id of the <see cref="User"/> that has been selected.</param>
        /// <returns>Json result containing the included user row for a multiple user selection.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupId")]
        public PartialViewResult GetIncludedUserRow(int groupId, int id)
        {
            var group = GetRepository<Group>().Get(groupId);

            var viewModel = new PeoplePickerItemViewModel(_roleService.GetUserForRole(group, id));
            return PartialView("EditorTemplates/PeoplePickerItemViewModel", viewModel);
        }

        /// <summary>
        /// Return the results of a search for available <see cref="User"/>s for selection.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to search for users with.</param>
        /// <param name="role">The role that is being requested.</param>
        /// <param name="searchTerm">Term to search users display name for.</param>
        /// <returns>Json result containing the retrieved users.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "groupId")]
        public JsonResult SearchRoleUsers(int groupId, AdditionalRole role, string searchTerm)
        {
            var group = GetRepository<Group>().Get(groupId);
            var userModels = _roleService.SearchUsersForRole(group, role, searchTerm)
                .Select(user => new PeoplePickerItemViewModel(user));

            return Json(userModels, JsonRequestBehavior.AllowGet);
        }
    }
}