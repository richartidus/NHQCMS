using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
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
        /// Service for interaction with a <see cref="Meeting"/>'s attendees.
        /// </summary>
        private IMeetingAttendanceService _meetingAttendanceService;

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
            var attendees = GetRepository<MeetingAttendee>().UnderlyingDbSet();
            var user = GetCurrentUser();
            var attendee = attendees
                .Where(a => a.Meeting.Id == id && a.User.Id == user.Id)
                .ToList();
            var meetingAttendee = new MeetingAttendee
            {
                Id = id,
                Meeting = GetRepository<Meeting>().Get(id),
                User = GetCurrentUser()
            };

            if (attendee.Count() == 1)
            {
                meetingAttendee = attendee.First();
            }

            var userIsAttending = _meetingAttendanceService.GetAttendanceStatus(meetingAttendee, meetingAttendee.Meeting);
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
            var meetingAttendee = new MeetingAttendee
            {
                Id = viewModel.MeetingId,
                Meeting = GetRepository<Meeting>().Get(viewModel.MeetingId),
                User = GetCurrentUser(),
                IsFirstMeeting = viewModel.FirstMeeting,
                IsLastMeeting = viewModel.LastMeeting
            };

            _meetingAttendanceService.ChangeAttendanceStatus(meetingAttendee, meetingAttendee.Meeting, viewModel.AttendanceStatus);

            var userIsAttending = _meetingAttendanceService.GetAttendanceStatus(meetingAttendee, meetingAttendee.Meeting);
            var meetingDetails = new MeetingDetailsViewModel(meetingAttendee.Meeting, userIsAttending);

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
            var attendees = _meetingAttendanceService.GetAttendees(meeting)
                .OrderByDescending(attendee => attendee.User.GetUserOwner().Name)
                .Select(selectedMeeting => new MeetingAttendeeJson(selectedMeeting.User));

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
