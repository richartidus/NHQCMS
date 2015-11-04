using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.GroupsLogo;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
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
        [RequireGroupPermission(Permission.GroupsManage, "GroupId")]
        public ActionResult Save(LogoViewModel viewModel)
        {
            var errorAlertView = new ErrorAlertView
            {
                Message = "Logo Upload Failed",
                Title = "Failed to save the Groups logo",
                Description = "If the problem persists, please contact your administrator"
            };

            var logoHelper = new Logo();
            ActionResult returnValue = errorAlertView.ErrorViewResult;

            var groupRepository = GetRepository<Group>();
            using (var transaction = groupRepository.BeginTransaction())
            {
                try
                {
                    var group = groupRepository.Get(viewModel.GroupId);
                    if (GetCurrentUser().IsActiveInGroup(group) && viewModel.IsValid())
                    {
                        group.GroupLogoLocation = logoHelper
                            .SetViewModel(viewModel)
                            .SaveToFile(m_serverPath)
                            .ToString();
                        groupRepository.Save(group);
                        transaction.Commit();
                        returnValue = RedirectToAction("Edit", "Group", new { groupId = viewModel.GroupId });
                    }
                    else
                    {
                        errorAlertView = new ErrorAlertView
                        {
                            Message = "You have tried to upload an image to a Group you are not part of",
                            Title = "Failed to save the Groups logo",
                            Description = "If the problem persists, please contact your administrator"
                        };
                        returnValue = errorAlertView.ErrorViewResult;
                    }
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
