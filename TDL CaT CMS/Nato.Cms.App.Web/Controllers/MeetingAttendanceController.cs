using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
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
        /// Service for interacting with <see cref="MeetingAttendee"/> entities.
        /// </summary>
        private readonly IMeetingAttendeeService _meetingAttendeeService;

        /// <summary>
        /// Service for interacting with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="meetingAttendeeService">Service for interaction with <see cref="MeetingAttendee"/> entities.</param>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> entities.</param>
        public MeetingAttendanceController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMeetingAttendeeService meetingAttendeeService,
            IMeetingService meetingService)
            : base(logger, unitOfWork)
        {
            _meetingAttendeeService = meetingAttendeeService
                ?? throw new ArgumentNullException(nameof(meetingAttendeeService), "Cannot be null.");
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null.");
        }

        /// <summary>
        /// Return the index page for viewing the attendance list.
        /// </summary>
        /// <param name="id">Id of the <see cref="Group"/> that the <see cref="Meeting"/> is for.</param>
        /// <returns>View for viewing the attendance list of a <see cref="Meeting"/>.</returns>
        [RequireInGroup("id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        public ActionResult Index(int id)
        {
            var user = GetCurrentUser();
            var meeting = _meetingService.Get(id);
            var builder = new MeetingAttendeeDomainModelBuilder();

            var meetingAttendee = builder
                .SetMeeting(meeting)
                .SetUser(user)
                .Build();

            if (_meetingAttendeeService.GetAttendanceStatus(
                user,
                _meetingService.Get(id)) == MeetingAttendanceStatus.Going)
            {
                meetingAttendee = _meetingAttendeeService.GetAttendee(user, meeting);
            }

            var userIsAttending = _meetingAttendeeService.GetAttendanceStatus(meetingAttendee.User, meetingAttendee.Meeting);
            var viewModel = new MeetingAttendanceIndexViewModel(meetingAttendee.Meeting, userIsAttending);

            return View(viewModel);
        }

        /// <summary>
        /// Retrieve the Index page, by providing the <see cref="Group"/> Id.
        /// </summary>
        /// <param name="id">Id of the <see cref="Group"/> that is used to retrieve the Index page.</param>
        /// <returns>The Index page, retrieved via the <see cref="Group"/> id.</returns>
        [RequireInGroup("id", ResolverIdSource.GroupId)]
        public ActionResult IndexByGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var viewResult = default(ActionResult);

            if (group.HasCurrentMeeting)
            {
                var defaultMeeting = group.CurrentMeeting;

                viewResult = RedirectToAction(nameof(MeetingAttendanceController.Index), "MeetingAttendance", new { id = defaultMeeting.Id });
            }
            else
            {
                var errorView = new ErrorAlertView
                {
                    Title = $"No Open Meetings for {group.Name}",
                    Message = "There are no open meetings associated with this group."
                };
                viewResult = errorView.ErrorViewResult;
            }

            return viewResult;
        }

        /// <summary>
        /// Processes a request to update a <see cref="User"/>s attendance to a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="viewModel">View model containing request.</param>
        /// <returns>View of the result of the request to update the <see cref="User"/>s attendance to a <see cref="Meeting"/>.</returns>
        [HttpPost]
        [RequireInGroup(nameof(MeetingAttendanceStatusResponseViewModel.MeetingId), ResolverIdSource.MeetingId)]
        public PartialViewResult UpdateAttendanceStatus(MeetingAttendanceStatusResponseViewModel viewModel)
        {
            var builder = new MeetingAttendeeDomainModelBuilder();
            var meetingAttendee = builder
                .SetUser(GetCurrentUser())
                .SetMeeting(GetRepository<Meeting>().Get(viewModel.MeetingId))
                .SetFirstMeeting(viewModel.FirstMeeting)
                .SetLastMeeting(viewModel.LastMeeting)
                .Build();

            if (viewModel.AttendanceStatus == MeetingAttendanceStatus.Going)
            {
                _meetingAttendeeService.SetAttending(meetingAttendee);
            }
            else if (viewModel.AttendanceStatus == MeetingAttendanceStatus.NotGoing)
            {
                _meetingAttendeeService.SetNotAttending(meetingAttendee);
            }

            var meetingDetails = new MeetingDetailsViewModel(meetingAttendee.Meeting, viewModel.AttendanceStatus);

            return PartialView("_MeetingDetailsPanel", meetingDetails);
        }

        /// <summary>
        /// Retrieve the attendenace list for a <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meetingId">The <see cref="Meeting"/> id to retrieve the list for.</param>
        /// <returns>Attendance list for a <see cref="Meeting"/>.</returns>
        [HttpGet]
        [RequireInGroup("meetingId", ResolverIdSource.MeetingId)]
        public JsonResult GetAttendanceList(int meetingId)
        {
            var meeting = GetRepository<Meeting>().Get(meetingId);
            var attendees = meeting.Attendees
                .OrderByDescending(attendee => attendee.User.GetUserOwner().Name)
                .Select(attendee => new MeetingAttendeeJson(attendee));

            return Json(attendees, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Generates and downloads the Attendance List word document.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the document for.</param>
        /// <returns>The generated Attendance List word document.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetAttendanceListDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var wordDocument = MeetingDocumentFactory.CreateAttendanceListWordDocument(meeting);

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Generates a view model and returns it with a modal.
        /// </summary>
        /// <param name="id">The Id of the meeting to build the view model with.</param>
        /// <returns>A modal.</returns>
        public PartialViewResult FirstOrLastMeetingModal(int id)
        {
            var viewModel = new MeetingAttendanceStatusResponseViewModel
            {
                MeetingId = id
            };

            return PartialView("../../Views/MeetingAttendance/_FirstOrLastMeetingModal", viewModel);
        }
    }
}
