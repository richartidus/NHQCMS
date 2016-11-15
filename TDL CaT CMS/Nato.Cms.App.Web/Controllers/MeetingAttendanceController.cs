using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for interaction with the attendance of <see cref="User"/>s for
    /// a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingAttendanceController : CmsController
    {
        /// <summary>
        /// Service for interaction with a <see cref="Meeting"/>'s attendees.
        /// </summary>
        private IMeetingAttendanceService _meetingAttendanceService;

        /// <summary>
        /// Builder for creating a <see cref="MeetingAttendanceIndexViewModel"/>.
        /// </summary>
        private MeetingAttendanceIndexViewModelBuilder _indexViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public MeetingAttendanceController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _meetingAttendanceService = new MeetingAttendanceService(unitOfWork);
            _indexViewModelBuilder = new MeetingAttendanceIndexViewModelBuilder(_meetingAttendanceService);
        }

        /// <summary>
        /// Return the index page for viewing the attendance list.
        /// </summary>
        /// <param name="id">Id of the <see cref="Group"/> that the <see cref="Meeting"/> is for.</param>
        /// <returns>View for viewing the attendance list of a <see cref="Meeting"/>.</returns>
        [RequireInGroup("id", ResolverIdSource.GroupId)]
        [GroupSideBar("id", ResolverIdSource.GroupId)]
        public ActionResult Index(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var meeting = group.HasCurrentMeeting ? group.CurrentMeeting : null;

            var viewModel = _indexViewModelBuilder
                .WithMeeting(meeting)
                .WithUser(GetCurrentUser())
                .Build();

            return View(viewModel);
        }
    }
}