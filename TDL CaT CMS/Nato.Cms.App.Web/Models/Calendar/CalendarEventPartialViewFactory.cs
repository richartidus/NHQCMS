using System;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Factory for constructing a partial view for viewing a <see cref="ICalendarEvent"/>.
    /// </summary>
    public class CalendarEventPartialViewFactory
    {
        /// <summary>
        /// The view for editing a <see cref="ICalendarEvent"/>.
        /// </summary>
        private const string EditPartialView = "~/Views/Calendar/_UpdateCalendarEventModal.cshtml";

        /// <summary>
        /// The view for viewing a <see cref="ICalendarEvent"/>.
        /// </summary>
        private const string ViewPartialView = "~/Views/Calendar/_ViewCalendarEventModal.cshtml";

        /// <summary>
        /// The view for viewing a <see cref="ICalendarEvent"/> that is related to a <see cref="Meeting"/>.
        /// </summary>
        private const string ViewMeetingEventPartialView = "~/Views/Calendar/_ViewMeetingCalendarEventModal.cshtml";

        /// <summary>
        /// The view for deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        private const string DeletePartialView = "~/Views/Calendar/_DeleteCalendarEventModal.cshtml";

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Meeting attendance service for handling the attendance of meetings.
        /// </summary>
        private readonly IMeetingAttendanceService _meetingAttendanceService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventPartialViewFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="meetingAttendanceService">Service for interaction with the attendance of <see cref="Meeting"/>s.</param>
        public CalendarEventPartialViewFactory(UnitOfWork unitOfWork, IMeetingAttendanceService meetingAttendanceService)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (meetingAttendanceService == null)
            {
                throw new ArgumentNullException(nameof(meetingAttendanceService), "Meeting Attendance service cannot be null.");
            }

            _unitOfWork = unitOfWork;
            _meetingAttendanceService = meetingAttendanceService;
        }

        /// <summary>
        /// Retrieve the partial view for viewing a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to view.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for view for the <see cref="ICalendarEvent"/>.</returns>
        public ViewDto GetViewEventView(ICalendarEvent calendarEvent, User currentUser)
        {
            var viewDto = default(ViewDto);
            if (calendarEvent.UserCanModify(currentUser))
            {
                viewDto = GetEditCalendarEventView(calendarEvent, currentUser);
            }
            else
            {
                viewDto = GetViewCalendarEventView(calendarEvent, currentUser);
            }

            return viewDto;
        }

        /// <summary>
        /// Retrieve the partial view for deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to view.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for view for the <see cref="ICalendarEvent"/>.</returns>
        public ViewDto GetDeleteEventView(ICalendarEvent calendarEvent, User currentUser)
        {
            var viewDto = default(ViewDto);
            if (calendarEvent.UserCanModify(currentUser))
            {
                viewDto = GetDeleteCalendarEventView(calendarEvent);
            }
            else
            {
                throw new CalendarAccessDeniedException(
                    $"User '{currentUser.FullName} cannot delete calendar event with the Id of '{calendarEvent.Id}'");
            }

            return viewDto;
        }

        /// <summary>
        /// Retrieve the view for deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to be deleted.</param>
        /// <returns>The data transfer object for viewing a calendar event.</returns>
        private static ViewDto GetDeleteCalendarEventView(ICalendarEvent calendarEvent)
        {
            var viewModel = new DeleteCalendarEventViewModel(calendarEvent);
            return new ViewDto(DeletePartialView, viewModel);
        }

        /// <summary>
        /// Retrieve the view for viewing a calendar event.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to retrieve the view for.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for viewing a calendar event.</returns>
        private ViewDto GetViewCalendarEventView(ICalendarEvent calendarEvent, User currentUser)
        {
            var meetingAttendee = new MeetingAttendee
            {
                Id = calendarEvent.Id,
                Meeting = _unitOfWork.GetRepository<Meeting>().Get(calendarEvent.Id),
                User = currentUser
            };
            var viewModel = default(ViewCalendarEventViewModel);
            var viewName = string.Empty;
            if (calendarEvent.EventScope == CalendarEventScope.Meeting)
            {
                var meeting = _unitOfWork.GetRepository<Meeting>().Get(calendarEvent.Id);
                var attendanceStatus = _meetingAttendanceService.GetAttendanceStatus(meetingAttendee, meeting);
                viewModel = new ViewMeetingCalendarEventViewModel(calendarEvent, meeting, attendanceStatus);
                viewName = ViewMeetingEventPartialView;
            }
            else
            {
                viewModel = new ViewCalendarEventViewModel(calendarEvent);
                viewName = ViewPartialView;
            }

            return new ViewDto(viewName, viewModel);
        }

        /// <summary>
        /// Retrieve the view for editing a calendar event.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to retrieve the view for.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for viewing a calendar event.</returns>
        private static ViewDto GetEditCalendarEventView(ICalendarEvent calendarEvent, User currentUser)
        {
            var viewModel = new UpdateCalendarEventViewModel(calendarEvent, currentUser.IsNato());
            return new ViewDto(EditPartialView, viewModel);
        }
    }
}