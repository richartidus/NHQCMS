using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    public class PermissionController : CmsController
    {
        public PermissionController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        public ActionResult Index()
        {
            var model = new PermissionsViewModel();

            var roleColumns = new Dictionary<int, string>();
            foreach (Account.Roles role in Enum.GetValues(typeof(Account.Roles)))
            {
                roleColumns.Add((int)role, EnumHelper.GetValueDisplayName<Account.Roles>(role));
            }

            var permissionRows = new List<CheckableTableRowViewModel>();
            foreach (Permission permission in Enum.GetValues(typeof(Permission)))
            {
                var row = new CheckableTableRowViewModel();
                foreach (var roleColumn in roleColumns)
                {
                    row.Items.Add(new CheckableTableItemViewModel()
                    {
                        ColumnId = roleColumn.Key,
                        RowId = (int)permission
                    });
                }

                permissionRows.Add(row);
            }

            model.PermissionsMatrix = new CheckableTableViewModel
            {
                Columns = roleColumns,
                Rows = permissionRows
            };

            return View("Index", model);
        }

        [HttpPost]
        public ActionResult Index(PermissionsViewModel model)
        {
            var allCheckableItems = new List<CheckableTableItemViewModel>();
            foreach (var row in model.PermissionsMatrix.Rows)
            {
                allCheckableItems.AddRange(row.Items);
            }

            foreach (var checkableItem in allCheckableItems.Where(checkItem => checkItem.Checked))
            {
                var permission = new GlobalPermission((Account.Roles) checkableItem.ColumnId, (Permission) checkableItem.RowId);
                GetRepository<GlobalPermission>().Save(permission);
            }

            return View("Index", model);
        }
    }
}