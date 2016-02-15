using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
using Nato.Cms.App.Web.Models.Permissions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling permission views.
    /// </summary>
    [RequireSuperUser]
    public class PermissionController : CmsController
    {
        /// <summary>
        /// Service to use when working with account override permissions.
        /// </summary>
        private readonly AccountPermissionsService m_accountPermissionsService;

        /// <summary>
        /// Service to use when working with global permissions.
        /// </summary>
        private readonly GlobalPermissionsService m_globalPermissionsService;

        /// <summary>
        /// Initialises the Permissions controller.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">UnitOfWork to use for database access.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profiles.</param>
        public PermissionController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_globalPermissionsService = new GlobalPermissionsService(
                UnitOfWork.GetRepository<GlobalPermission>());
            m_accountPermissionsService = new AccountPermissionsService(
                UnitOfWork.GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Gets a form containing an editor for the global permissions matrix.
        /// </summary>
        /// <returns>Form containing permissions matrix.</returns>
        [HttpGet]
        public ActionResult GlobalMatrix()
        {
            var model = PopulatePermissionsViewModelProperties(new GlobalPermissionsMatrixViewModel());

            var existingPermissions = GetRepository<GlobalPermission>().Get();
            foreach (var existingPermission in existingPermissions)
            {
                var matrixItem = model.PermissionsMatrix.AllItems.FirstOrDefault(
                    item =>
                        item.RowId == (int)existingPermission.Permission &&
                        item.ColumnId == (int)existingPermission.Role);
                if (matrixItem != null)
                {
                    matrixItem.Checked = true;
                }
            }

            return View("GlobalMatrix", model);
        }

        /// <summary>
        /// Populates the common properties of the permissions view model.
        /// </summary>
        /// <param name="viewModel">The view model to populate.</param>
        /// <returns>Populated view model.</returns>
        private GlobalPermissionsMatrixViewModel PopulatePermissionsViewModelProperties(
            GlobalPermissionsMatrixViewModel viewModel)
        {
            viewModel.PermissionsMatrix.Headers = GetGlobalPermissionMatrixHeaders();
            viewModel.PermissionsMatrix.Rows = GetPermissionMatrixRows(viewModel.PermissionsMatrix.Headers);

            return viewModel;
        }

        /// <summary>
        /// Gets the rows of the global permission matrix table.
        /// </summary>
        /// <param name="roleColumns">The header columns (roles) of the table.</param>
        /// <returns>Rows of the permission matrix table (all selections set to unchecked).</returns>
        private IEnumerable<MatrixTableRowEditorModel> GetPermissionMatrixRows(
            Dictionary<int, string> roleColumns)
        {
            var permissionRows = new List<MatrixTableRowEditorModel>();

            foreach (Permission permission in Enum.GetValues(typeof(Permission)))
            {
                var row = new MatrixTableRowEditorModel
                {
                    Label = EnumHelper.GetValueDisplayName<Permission>(permission), 
                    Columns = GetGlobalPermissionsMatrixColumnsForRow(permission, roleColumns)
                };
                permissionRows.Add(row);
            }

            return permissionRows;
        }

        /// <summary>
        /// Gets the individual items in the permissions matrix table for a single row.
        /// </summary>
        /// <param name="permission">The permission the row is for.</param>
        /// <param name="roleColumns">The roles (columns) that the permission can be assigned to.</param>
        /// <returns>List of selectable permissions/role assignments for the role.</returns>
        private List<MatrixTableItemEditorModel> GetGlobalPermissionsMatrixColumnsForRow(
            Permission permission, 
            Dictionary<int, string> roleColumns)
        {
            return roleColumns
                .Select(
                    role => new MatrixTableItemEditorModel
                    {
                        ColumnId = role.Key, 
                        RowId = (int)permission
                    })
                .ToList();
        }

        /// <summary>
        /// Gets the headers for the global permissions matrix table.
        /// </summary>
        /// <returns>Headers for the Global Permissions Matrix table.</returns>
        private Dictionary<int, string> GetGlobalPermissionMatrixHeaders()
        {
            return Enum.GetValues(typeof(Role))
                .Cast<Role>()
                .ToDictionary(
                    role => (int)role, 
                    role => EnumHelper.GetValueDisplayName<Role>(role));
        }

        /// <summary>
        /// Saves changes to the global permissions matrix.
        /// </summary>
        /// <param name="model">The new permissions matrix to use.</param>
        /// <returns>View containing permissions matrix and outcome.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GlobalMatrix([Bind(Include = "PermissionsMatrix")] GlobalPermissionsMatrixViewModel model)
        {
            try
            {
                m_globalPermissionsService.ReplaceGlobalPermissions(model.SelectedGlobalPermissions);
            }
            catch (Exception exception)
            {
                LogExceptionAndAddToModelStateError(exception);
            }

            return View("GlobalMatrix", PopulatePermissionsViewModelProperties(model));
        }

        /// <summary>
        /// Gets a view to override specific permissions for a users account.
        /// </summary>
        /// <param name="id">Database ID of the account to grant extra permissions to.</param>
        /// <returns>View containing permissions matrix for requested account.</returns>
        [HttpGet]
        [RequireGroupPermission(Permission.GroupsManage, "id", GroupIdSource.AccountId)]
        [GroupSideBar("id", GroupIdSource.AccountId)]
        public ActionResult AccountMatrix(int id)
        {
            var account = GetRepository<Account>().Get(id);
            var model = PopulateAccountPermissionsMatrixViewModel(new AccountPermissionsMatrixViewModel(), account);

            return View("AccountMatrix", model);
        }

        /// <summary>
        /// Updates the permissions on an account using the passed model.
        /// </summary>
        /// <param name="model">Model to use to update the account permissions.</param>
        /// <returns>View containing permissions matrix and outcome message.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireGroupPermission(Permission.GroupsManage, "AccountId", GroupIdSource.AccountId)]
        [GroupSideBar("id", GroupIdSource.AccountId)]
        public ActionResult AccountMatrix(
            [Bind(Include = "AccountId,PermissionsMatrix")] AccountPermissionsMatrixViewModel model)
        {
            var targetAccount = GetRepository<Account>().Get(model.AccountId);

            try
            {
                m_accountPermissionsService.ReplaceAccountPermissions(targetAccount, model.SelectedPermissions);
                model.SaveSuccessful = true;
            }
            catch (Exception exception)
            {
                LogExceptionAndAddToModelStateError(exception);
            }

            return View("AccountMatrix", PopulateAccountPermissionsMatrixViewModel(model, targetAccount));
        }

        /// <summary>
        /// Populates the common properties of the account permissions view model.
        /// </summary>
        /// <param name="viewModel">The view model to populate.</param>
        /// <param name="account">The account the view model is for.</param>
        /// <returns>Populated view model.</returns>
        private AccountPermissionsMatrixViewModel PopulateAccountPermissionsMatrixViewModel(
            AccountPermissionsMatrixViewModel viewModel, 
            Account account)
        {
            viewModel.AccountId = account.Id;
            viewModel.UserFullName = string.Format("{0} {1}", account.User.FirstName, account.User.LastName);
            viewModel.GroupId = account.Group.Id;
            viewModel.GroupName = account.Group.Name;
            viewModel.InheritedRoleName = EnumHelper.GetValueDisplayName<Role>(account.Role);

            // Temporarily hold checked permissions in variable so we can restore them after resetting the ModelState.
            var selectedPermissions = viewModel.SelectedPermissions;
            ResetPermissionsMatrixModelStateKeys();

            viewModel.PermissionsMatrix.Rows = GetPermissionMatrixRows(viewModel.PermissionsMatrix.Headers);

            var inheritedPermissions = GetRepository<GlobalPermission>()
                .Get(globalPermission => globalPermission.Role == account.Role)
                .Select(globalPermission => globalPermission.Permission);
            viewModel.MarkPermissions(inheritedPermissions, true);

            var existingPermissions = GetRepository<AccountPermission>()
                .Get(accountPermission => accountPermission.Account.Id == account.Id)
                .Select(accountPermission => accountPermission.Permission);
            viewModel.MarkPermissions(existingPermissions, false);

            viewModel.MarkPermissions(selectedPermissions, false);

            return viewModel;
        }

        /// <summary>
        /// Reset the PermissionsMatrix ModelState so the returned disabled check boxes don't interfere with re-populating the model.
        /// </summary>
        private void ResetPermissionsMatrixModelStateKeys()
        {
            foreach (
                var modelStateKey in
                    ModelState.Where(modelState => modelState.Key.Contains("PermissionsMatrix")).ToList())
            {
                ModelState.Remove(modelStateKey.Key);
            }
        }
    }
}
