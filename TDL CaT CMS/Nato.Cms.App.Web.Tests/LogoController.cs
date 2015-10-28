using System;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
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
            IProfileService profileService) : base(logger, unitOfWork, membershipService, profileService) { }

        public JsonResult Save(HttpPostedFileBase image)
        {
            if (image.InputStream == null)
            return Json(new { Success = false });
                return Json(new { Success = true });                
        }
    }
}
