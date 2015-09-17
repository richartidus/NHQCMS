using System;
using System.Collections.Generic;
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
            model.PermissionsMatrix = new CheckableTableViewModel();

            foreach (Account.Roles role in Enum.GetValues(typeof (Account.Roles)))
            {
                model.PermissionsMatrix.Columns.Add((int)role, EnumHelper.GetValueDisplayName<Account.Roles>(role));
            }
            foreach (Permission permission in Enum.GetValues(typeof(Permission)))
            {
                model.PermissionsMatrix.Rows.Add((int)permission, EnumHelper.GetValueDisplayName<Permission>(permission));
            }

            return View("Index", model);
        }
    }
}