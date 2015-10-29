using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Responsible for uploading and fetching <see cref="Group"/> logos
    /// </summary>
    class LogoController : CmsController
    {
        public LogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService,
            IProfileService profileService, string serverPath = "")
            : base(logger, unitOfWork, membershipService, profileService)
        {
            if (serverPath == "")
            {
                m_serverPath = System.Web.HttpContext.Current.Server.MapPath(m_groupLogoDirectory);
            }
            else
            {
                m_serverPath = serverPath;
            }
        }

        /// <summary>
        /// Location of the logo images that groups use
        /// </summary>
        private const string m_groupLogoDirectory = "~/Content/img/GroupLogos";

        /// <summary>
        /// Local store for the servers path (i.e. the url of the server)
        /// </summary>
        private string m_serverPath;

        public JsonResult Save(LogoViewModel viewModel)
        {
            var returnValue = Json(new { Success = false });
            var logoHelper  = new LogoHelper();

            if (viewModel.IsValid())
            {
                var imageLocation = logoHelper
                    .SetViewModel(viewModel)
                    .SaveToFile(m_serverPath)
                    .ToString();



                returnValue = Json(new { Success = true });
            }

            return returnValue;
        }
    }
}
