using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementRecordController : CmsController
    {
        public MovementRecordController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {

        }

        //
        // GET: /MovementRecord/
        public ActionResult Index()
        {
            var viewModel = PopulateViewModel();
            return View(viewModel);
        }

        private MovementRecordViewModel PopulateViewModel()
        {
            var minimumMeetingDate = new DateTime(2012, 1, 1);
            var viewModel = new MovementRecordViewModel();
            viewModel.Meetings = GetMeetingsSinceGivenTime(minimumMeetingDate);
            return viewModel;
        }

        private SelectList GetMeetingsSinceGivenTime(DateTime minimumMeetingDate)
        {
            var meetings = new SelectList(GetRepository<Meeting>()
                .Get()
                .Where(m => m.Start > minimumMeetingDate)
                .OrderByDescending(m => m.Number), "Id", "Number");
            return meetings;
        }
	}
}