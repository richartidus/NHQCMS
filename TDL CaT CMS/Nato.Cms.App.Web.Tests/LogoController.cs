using System;
using System.Collections.Generic;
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
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        public JsonResult Save(HttpPostedFileBase image)
        {
            var returnValue = Json(new { Success = false });
            var listOfAcceptableFileTypes = new List<string>
            {
                "image/gif",
                "image/jpeg",
                "image/pjpeg",
                "image/png"
            };

            if (image.InputStream != null
                && listOfAcceptableFileTypes.Contains(image.ContentType)
                && image.FileName.Length < 100)
            {
                returnValue = Json(new { Success = true });                
            }

            return returnValue;
        }
    }
}
