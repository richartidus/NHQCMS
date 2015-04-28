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

        /// <summary>
        /// If no Meeting Id is supplied to the Index route, then the user is redirected to the latest meeting.
        /// </summary>
        /// <param name="id">Meeting Id.</param>
        /// <returns>Returns the Movement Record for the given meeting.</returns>
        public ActionResult Index(int? id)
        {
            if (id == null)
            {
                var meetings = GetRepository<Meeting>()
                    .Get();
                var latestMeetingDate = meetings
                    .Select(m => m.Start)
                    .Max();
                id = meetings
                    .Where(m => m.Start == latestMeetingDate)
                    .Select(m => m.Id)
                    .FirstOrDefault();
            }
            var viewModel = PopulateViewModel(id);
            return View(viewModel);
        }

        private MovementRecordViewModel PopulateViewModel(int? id)
        {
            var minimumMeetingDate = new DateTime(2012, 1, 1);
            var viewModel = new MovementRecordViewModel();
            viewModel.Meetings = GetMeetingsSinceGivenTime(minimumMeetingDate);
            viewModel.CurrentMeetingId = (int)id;
            return viewModel;
        }

        /// <summary>
        /// Generates the meeting numbers.
        /// </summary>
        /// <param name="minimumMeetingDate"></param>
        /// <returns></returns>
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