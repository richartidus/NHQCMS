using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class CloseMeetingController : CmsController
    {
        public CloseMeetingController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {

        }

        /// <summary>
        /// Given a Meeting Id, close a meeting.
        /// - Check that all Meeting Actions are closed.
        /// - Check that all active Change Proposals have a Section Movement Record.
        /// - The Next Meeting has been entered.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult CloseMeeting(int id)
        {
            return View();
        }
	}
}