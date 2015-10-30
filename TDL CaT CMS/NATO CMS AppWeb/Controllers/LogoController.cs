using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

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
        public JsonResult Save(LogoViewModel viewModel)
        {
            var returnValue = Json(new { Success = false });
            var logoHelper  = new LogoHelper();

            if (viewModel.IsValid())
            {
                var groupRepository = GetRepository<Group>();
                using (var transaction = groupRepository.BeginTransaction())
                {
                    try
                    {
                        var group = groupRepository.Get(viewModel.GroupId);
                        group.GroupLogoLocation = logoHelper
                            .SetViewModel(viewModel)
                            .SaveToFile(m_serverPath)
                            .ToString();
                        groupRepository.Save(group);
                        transaction.Commit();
                        returnValue = Json(new { Success = true });
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                    }
                }
            }

            return returnValue;
        }

        public ActionResult Index()
        {
            var logoViewModel = new LogoViewModel();
            return View(logoViewModel);
        }
    }
}
