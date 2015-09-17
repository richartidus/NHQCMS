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
            var model = new PermissionsViewModel();

            var roleColumns = new Dictionary<int, string>();
            foreach (Account.Roles role in Enum.GetValues(typeof(Account.Roles)))
            {
                roleColumns.Add((int)role, EnumHelper.GetValueDisplayName<Account.Roles>(role));
            }

            var permissionRows = new List<MatrixTableRowEditorModel>();
            foreach (Permission permission in Enum.GetValues(typeof(Permission)))
            {
                var row = new MatrixTableRowEditorModel();
                row.Label = EnumHelper.GetValueDisplayName<Permission>(permission);
                foreach (var roleColumn in roleColumns)
                {
                    row.Columns.Add(new MatrixTableItemEditorModel()
                    {
                        ColumnId = roleColumn.Key,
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
        /// Saves changes to the global permissions matrix.
        /// </summary>
        /// <param name="model">The new permissions matrix to use.</param>
        /// <returns>View containing permissions matrix and outcome.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GlobalMatrix(PermissionsViewModel model)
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