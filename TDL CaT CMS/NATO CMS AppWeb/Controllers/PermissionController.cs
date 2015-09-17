using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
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
            var model = new GlobalPermissionsMatrixViewModel();

            var roleColumns = GetGlobalPermissionMatrixHeaders();

            var permissionRows = new List<MatrixTableRowEditorModel>();
            foreach (Permission permission in Enum.GetValues(typeof(Permission)))
            {
                var row = new MatrixTableRowEditorModel
                {
                    Label = EnumHelper.GetValueDisplayName<Permission>(permission)
                };

                foreach (var role in roleColumns)
                {
                    row.Columns.Add(new MatrixTableItemEditorModel
                    {
                        ColumnId = role.Key,
                        RowId = (int)permission
                    });
                }

                permissionRows.Add(row);
            }

            model.PermissionsMatrix = new MatrixTableEditorModel
            {
                Headers = roleColumns,
                Rows = permissionRows
            };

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

            return viewModel;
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
            var allCheckableItems = new List<MatrixTableItemEditorModel>();
            foreach (var row in model.PermissionsMatrix.Rows)
            {
                allCheckableItems.AddRange(row.Columns);
            }

            foreach (var checkableItem in allCheckableItems.Where(checkItem => checkItem.Checked))
            {
                var permission = new GlobalPermission((Account.Roles) checkableItem.ColumnId, (Permission) checkableItem.RowId);
                GetRepository<GlobalPermission>().Save(permission);
            }

            return View("GlobalMatrix", model);
        }
    }
}