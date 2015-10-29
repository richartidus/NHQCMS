using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling request for Cms-wide role management
    /// </summary>
    public class CmsGlobalRoleController : CmsController
    {
        /// <summary>
        /// Constructs the controller, providing the needed objects to inherit from the base class
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="notificationService">Notification service to use for providing notifications</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        public CmsGlobalRoleController(ILogger logger, UnitOfWork unitOfWork, INotificationService notificationService,
            IMembershipService membershipService, IProfileService profileService)
            :base(logger,unitOfWork,membershipService,profileService)
        {
        }

        /// Returns a view for managing the cms-wide roles within the system
        /// </summary>
        /// <returns>A view for managing the cms-wide roles within the system</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Manage()
        {
            var roles = GetRepository<CmsGlobalRole>().Get();
            var viewModel = ConvertRolesToManageViewModel(roles);
            return View(viewModel);
        }

        [HttpPost]
        [RequireSuperUser]
        public ActionResult Manage(CmsGlobalRoleManageViewModel viewModel)
        {
            return default(ActionResult);
        }

        /// <summary>
        /// Convert a list of roles to a manage view model
        /// </summary>
        /// <param name="roles">Roles to convert to a manage view model</param>
        /// <returns>A manage view model</returns>
        private CmsGlobalRoleManageViewModel ConvertRolesToManageViewModel(IEnumerable<CmsGlobalRole> roles)
        {
            var globalRoles = GetRepository<CmsGlobalRole>().Get();
    
            var manageViewModel = new CmsGlobalRoleManageViewModel() { 
           
            };

            manageViewModel.DeputyDirectorId = globalRoles.Where(r => r.Role == GlobalRole.DeputyDirector).FirstOrDefault().User.Id;
            manageViewModel.DeputyDirectorName = UserHelper.GetFullUserName(globalRoles.Where(m => m.Role == GlobalRole.DeputyDirector).FirstOrDefault().User);
            manageViewModel.ChairmanId = globalRoles.Where(r => r.Role == GlobalRole.NationalCoViceChairman).FirstOrDefault().User.Id;
            manageViewModel.ChairmanName = UserHelper.GetFullUserName(globalRoles.Where(r => r.Role == GlobalRole.NationalCoViceChairman).FirstOrDefault().User);
            manageViewModel.DirectorUserId = globalRoles.Where(r => r.Role == GlobalRole.Director).FirstOrDefault().User.Id;
            manageViewModel.DirectorName = UserHelper.GetFullUserName(globalRoles.Where(r => r.Role == GlobalRole.Director).FirstOrDefault().User);
            return manageViewModel;
        }

        
    }
}