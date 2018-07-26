using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.Calendar;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling interacting
    /// </summary>
    public class CalendarController : CmsController
    {
        /// <summary>
        /// Service for interacting with a SharePoint calendar.
        /// </summary>
        private readonly ICalendarService _calendarService;

        /// <summary>
        /// Service for interaction with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Factory for the construction of partial views for a <see cref="ICalendarEvent"/>.
        /// </summary>
        private readonly CalendarEventPartialViewFactory _viewFactory;

        /// <summary>
        /// Builder for building a <see cref="ViewMeetingCalendarEventViewModel"/>.
        /// </summary>
        private ViewMeetingCalendarEventViewModelBuilder _viewMeetingCalendarEventViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarController"/> class.
        /// </summary>
        /// <param name="calendarService">Calendar service for interaction with SharePoint calendars.</param>
        /// <param name="meetingService">Service for interaction with <see cref="Meeting"/> entities.</param>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public CalendarController(
            ICalendarService calendarService,
            IMeetingService meetingService,
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _calendarService = calendarService
                ?? throw new ArgumentNullException(nameof(calendarService), "Cannot be null.");
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null.");
            _viewFactory = new CalendarEventPartialViewFactory(unitOfWork, new MeetingAttendeeService(unitOfWork));
            _viewMeetingCalendarEventViewModelBuilder = new ViewMeetingCalendarEventViewModelBuilder();
        }

        /// <summary>
        /// Get the calendar for the CMS instance.
        /// </summary>
        /// <returns>View for showing a calendar.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var currentUser = GetCurrentUser();

            // Check that any of the user's accounts have the required permission to create calendar events.
            var canCreateEvents = false;
            var roleChecker = new PermissionChecker(
                UnitOfWork.GetRepository<GlobalPermission>(),
                UnitOfWork.GetRepository<AccountPermission>());
            foreach (var account in currentUser.Accounts)
            {
                if (canCreateEvents == false)
                {
                    canCreateEvents = roleChecker.HasPermission(account, Permission.CalendarEdit);
                }
            }

            var viewModel = new CalendarViewModel(GetRepository<Group>().UnderlyingDbSet(), currentUser, canCreateEvents);
            return View(viewModel);
        }

        /// <summary>
        /// Retrieve the data for the Calendar.
        /// </summary>
        /// <param name="start">The start date parameter for the calendar events.</param>
        /// <param name="end">The end date parameter for the calendar events.</param>
        /// <returns>Json data for the Calendar.</returns>
        [HttpGet]
        public ContentResult GetCalendarEvents(DateTime start, DateTime end)
        {
            var jsonEvents = _calendarService.GetCalendarEvents(GetCurrentUser(), start, end).ToJson();
            var json = JsonConvert.SerializeObject(jsonEvents, new IsoDateTimeConverter());
            return new ContentResult
            {
                ContentType = "application/json",
                Content = json
            };
        }

        /// <summary>
        /// Retrieve the details of a <see cref="ICalendarEvent"/> within a modal.
        /// </summary>
        /// <param name="eventId">The Id of the <see cref="ICalendarEvent"/> to retrieve.</param>
        /// <param name="eventScope">The scope of the event to retrieve.</param>
        /// <returns>The details of a <see cref="ICalendarEvent"/> within a modal.</returns>
        [HttpGet]
        public PartialViewResult CalendarEventDetailsModal(int eventId, CalendarEventScope eventScope)
        {
            var meetingViewModel = default(ViewMeetingCalendarEventViewModel);
            var calendarViewModel = default(ViewDto);
            var currentUser = GetCurrentUser();
            var returnResult = default(PartialViewResult);

            if (eventScope == CalendarEventScope.Meeting)
            {
                var meeting = _meetingService.Get(eventId);
                meetingViewModel = _viewMeetingCalendarEventViewModelBuilder
                    .SetCurrentUser(currentUser)
                    .SetMeeting(meeting)
                    .Build();
                returnResult = PartialView("_ViewMeetingCalendarEventModal", meetingViewModel);
            }
            else
            {
                var calendarEvent = _calendarService.GetCalendarEvent(eventId, eventScope, GetCurrentUser());
                calendarViewModel = _viewFactory.GetViewEventView(calendarEvent, GetCurrentUser());
                returnResult = PartialView(calendarViewModel.ViewName, calendarViewModel.Model);
            }

            return returnResult;
        }

        /// <summary>
        /// Retrieve the modal body containing details of deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="ICalendarEvent"/> to delete.</param>
        /// <returns>View containing the details of the <see cref="ICalendarEvent"/> to delete.</returns>
        [HttpGet]
        public PartialViewResult DeleteCalendarEventModal(int id)
        {
            var currentUser = GetCurrentUser();
            var calendarEvent = _calendarService.GetCalendarEvent(id, CalendarEventScope.Calendar, currentUser);
            var viewDto = _viewFactory.GetDeleteEventView(calendarEvent, currentUser);

            return PartialView(viewDto.ViewName, viewDto.Model);
        }

        /// <summary>
        /// Processes a request to delete a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="id">Id of the event to be deleted.</param>
        /// <returns>Partial view containing the result of the delete operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult DeleteCalendarEvent(int id)
        {
            var calendarEvent = _calendarService.GetCalendarEvent(id, CalendarEventScope.Calendar, GetCurrentUser());

            _calendarService.DeleteCalendarEvent(calendarEvent, GetCurrentUser());

            return default(PartialViewResult);
        }

        /// <summary>
        /// Retrieves the modal contents for creating a <see cref="BaseCalendarEvent"/>.
        /// </summary>
        /// <returns>Modal for creating a calendar event.</returns>
        [HttpGet]
        public PartialViewResult NewCalendarEventModal()
        {
            var viewModel = new NewCalendarEventViewModel(GetCurrentUser().IsNato());

            return PartialView("_AddCalendarEventModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="viewModel">View model containing the data for creating a new calendar event.</param>
        /// <returns>Partial view containing the data for creating a new calendar event.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewCalendarEventModal(NewCalendarEventViewModel viewModel)
        {
            var partialView = PartialView("_AddCalendarEventModal", viewModel);
            Response.StatusCode = 400;

            var currentUser = GetCurrentUser();

            // Check that any of the user's accounts have the required permission to create calendar events.
            var canCreateEvents = false;
            var roleChecker = new PermissionChecker(
                UnitOfWork.GetRepository<GlobalPermission>(),
                UnitOfWork.GetRepository<AccountPermission>());
            foreach (var account in currentUser.Accounts)
            {
                if (canCreateEvents == false)
                {
                    canCreateEvents = roleChecker.HasPermission(account, Permission.CalendarEdit);
                }
            }

            if (canCreateEvents == false)
            {
                throw new MissingPermissionException($"Current user does not have the '{nameof(Permission.CalendarEdit)}' permission.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var userCalendarEvent = viewModel.ToDomainModel(currentUser);
                    _calendarService.CreateCalendarEvent(userCalendarEvent);
                    partialView = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return partialView;
        }

        /// <summary>
        /// Processes a request to update an existing <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="viewModel">View model containing the data for updating a calendar event.</param>
        /// <returns>Partial view result containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdateCalendarEvent(UpdateCalendarEventViewModel viewModel)
        {
            var partialView = PartialView("_UpdateCalendarEventModal", viewModel);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                try
                {
                    var userCalendarEvent = viewModel.ToDomainModel(GetCurrentUser());
                    _calendarService.UpdateCalendarEvent(userCalendarEvent, GetCurrentUser());
                    partialView = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return partialView;
        }
    }
}