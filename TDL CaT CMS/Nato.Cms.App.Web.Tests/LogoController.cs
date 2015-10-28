using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Tests
{
    class LogoController : CmsController
    {
        public LogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService) : base(logger, unitOfWork, membershipService, profileService)
        {
        }
    }
}
