using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
using Nato.Cms.App.Web.Models.Permissions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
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
        /// Initialises the Permissions controller.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">UnitOfWork to use for database access.</param>
        /// <param name="membershipService">The service to use for working with ASP.NET membership.</param>
        /// <param name="profileService">The service to use for working with ASP.NET profiles.</param>
        public PermissionController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        /// <summary>
        /// Gets a form containing an editor for the global permissions matrix.
        /// </summary>
        /// <returns>Form containing permissions matrix.</returns>
        [HttpGet]
        public ActionResult GlobalMatrix()
        {
            var model = PopulatePermissionsViewModelProperties(new GlobalPermissionsMatrixViewModel());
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
            viewModel.PermissionsMatrix.Rows = GetGlobalPermissionMatrixRows(viewModel.PermissionsMatrix.Headers);

            return viewModel;
        }

        /// <summary>
        /// Gets the rows of the global permission matrix table.
        /// </summary>
        /// <param name="roleColumns">The header columns (roles) of the table.</param>
        /// <returns>Rows of the permission matrix table (all selections set to unchecked).</returns>
        private IEnumerable<MatrixTableRowEditorModel> GetGlobalPermissionMatrixRows(
            Dictionary<int, string> roleColumns)
        {
            var permissionRows = new List<MatrixTableRowEditorModel>();

            foreach (Permission permission in Enum.GetValues(typeof (Permission)))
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
            Permission permission, Dictionary<int, string> roleColumns)
        {
            return roleColumns
                .Select(role => new MatrixTableItemEditorModel
                    { ColumnId = role.Key, RowId = (int) permission })
                .ToList();
        }

        /// <summary>
        /// Gets the headers for the global permissions matrix table.
        /// </summary>
        /// <returns>Headers for the Global Permissions Matrix table.</returns>
        private Dictionary<int, string> GetGlobalPermissionMatrixHeaders()
        {
            return Enum.GetValues(typeof (Account.Roles))
                .Cast<Account.Roles>()
                .ToDictionary(
                    role => (int) role,
                    role => EnumHelper.GetValueDisplayName<Account.Roles>(role));
        }

        /// <summary>
        /// Saves changes to the global permissions matrix.
        /// </summary>
        /// <param name="model">The new permissions matrix to use.</param>
        /// <returns>View containing permissions matrix and outcome.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GlobalMatrix(GlobalPermissionsMatrixViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<GlobalPermission>().BeginTransaction())
                {
                    try
                    {
                        ReplaceGlobalPermissions(
                            ConvertMatrixItemsToGlobalPermissions(model.PermissionsMatrix.AllCheckedItems));
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return View("GlobalMatrix", model);
        }

        /// <summary>
        /// Removes existing global permissions and replaces them with new permissions.
        /// </summary>
        /// <param name="newPermissions">The new global permissions to store.</param>
        private void ReplaceGlobalPermissions(IEnumerable<GlobalPermission> newPermissions)
        {
            RemoveExistingGlobalPermissions();

            foreach (var newPermission in newPermissions)
            {
                GetRepository<GlobalPermission>().Save(newPermission);
            }
        }

        /// <summary>
        /// Converts matrix items to GlobalPermission domain objects.
        /// </summary>
        /// <param name="matrixItems">The matrix items to convert from.</param>
        /// <returns>Enumerable of GlobalPermission objects from the matrix.</returns>
        private IEnumerable<GlobalPermission> ConvertMatrixItemsToGlobalPermissions(
            IEnumerable<MatrixTableItemEditorModel> matrixItems)
        {
            return matrixItems
                .Select(item => new GlobalPermission((Account.Roles) item.ColumnId, (Permission) item.RowId));
        }

        /// <summary>
        /// Deletes all current Global Permissions.
        /// </summary>
        private void RemoveExistingGlobalPermissions()
        {
            foreach (var existingPermissionId in GetRepository<GlobalPermission>().Get().Select(permission => permission.Id))
            {
                GetRepository<GlobalPermission>().Delete(existingPermissionId);
            }
        }
    }
}