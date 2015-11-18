using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class ImsHeaderLogoController : CmsController
    {
        public ImsHeaderLogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        public ActionResult Index()
        {
            var viewModel = GetRepository<ImsHeaderLogo>().Get()
                .Select(imsHeaderLogo => new ImsHeaderLogoViewModel
                {
                    Id = imsHeaderLogo.Id,
                    DisplayName = imsHeaderLogo.DisplayName
                });

            return View("Index", viewModel);
        }
    }
}