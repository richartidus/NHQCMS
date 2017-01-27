using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.SystemInfo;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class SystemInfoController : CmsController
    {
        public SystemInfoController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        public ActionResult Index()
        {
            var sharePointContext = GetSharePointContext();
            sharePointContext.ExecuteQuery();

            var viewModel = new SystemInfoViewModel
            {
                SharePointServerVersion = sharePointContext.ServerVersion.ToString(),
                SharePointClientVersion = FileVersionInfo.GetVersionInfo(Assembly.Load("Microsoft.SharePoint.Client").Location).ProductVersion,
                SharePointClientRuntimeVersion = FileVersionInfo.GetVersionInfo(Assembly.Load("Microsoft.SharePoint.Client.Runtime").Location).ProductVersion
            };

            return View(viewModel);
        }
    }
}