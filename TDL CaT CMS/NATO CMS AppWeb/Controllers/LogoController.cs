using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.GroupsLogo;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Responsible for uploading and fetching <see cref="Group"/> logos
    /// </summary>
    public class LogoController : CmsController
    {
        /// <summary>
        /// Location of the logo images that groups use
        /// </summary>
        private const string m_groupLogoDirectory = "~/Content/img/GroupLogos";

        /// <summary>
        /// Local store for the servers path (i.e. the url of the server)
        /// </summary>
        private readonly string m_serverPath;

        public LogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService,
            IProfileService profileService, string serverPath = "")
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_serverPath = serverPath == "" ? System.Web.HttpContext.Current.Server.MapPath(m_groupLogoDirectory) : serverPath;
        }

        /// <summary>
        /// Used to save a <see cref="Group"/> logo
        /// </summary>
        /// <param name="viewModel">Data from the view</param>
        /// <returns>Success = true if the action was a success</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireGroupPermission(Permission.GroupsManage, "GroupId")]
        public ActionResult Save(LogoViewModel viewModel)
        {
            var errorAlertView = new ErrorAlertView
            {
                Message     = "Logo Upload Failed",
                Title       = "Failed to save the Groups logo",
                Description = "If the problem persists, please contact your administrator"
            };

            ActionResult returnValue = errorAlertView.ErrorViewResult;
            var logoHelper = new Logo();

            var groupRepository = GetRepository<Group>();
            using (var transaction = groupRepository.BeginTransaction())
            {
                try
                {
                    var group = groupRepository.Get(viewModel.GroupId);
                    RequireCurrentUserHasGroupPermission(group, Permission.GroupsManage);
                    if (viewModel.IsValid())
                    {
                        group.GroupLogoLocation = logoHelper
                            .SetViewModel(viewModel)
                            .SaveToFile(m_serverPath)
                            .ToString();
                        groupRepository.Save(group);
                        transaction.Commit();
                        returnValue = RedirectToAction("Edit", "Group", new {groupId = viewModel.GroupId});
                    }
                }
                catch (MissingPermissionException missingPermissionException)
                {
                    transaction.Rollback();

                    errorAlertView = new ErrorAlertView
                    {
                        Message     = missingPermissionException.Message,
                        Title       = "Failed to save the Groups logo",
                        Description = "If the problem persists, please contact your administrator"
                    };
                    returnValue = errorAlertView.ErrorViewResult;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Loads the page for uploading a new image
        /// </summary>
        [RequireGroupPermission(Permission.GroupsManage, "id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            var viewModel = new LogoViewModel
            {
                GroupId = id
            };

            return View(viewModel);
        }
    }
}
