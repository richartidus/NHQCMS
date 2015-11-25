using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ReviewController : CmsController
    {
        public ReviewController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        public ActionResult Dashboard()
        {
            return View();
        }
	}
}