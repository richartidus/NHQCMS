using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Factory for constructing a partial view for viewing a <see cref="ICalendarEvent"/>.
    /// </summary>
    public static class CalendarEventPartialViewFactory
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
        /// The view for deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        private const string DeletePartialView = "~/Views/Calendar/_DeleteCalendarEventModal.cshtml";

        /// <summary>
        /// Retrieve the partial view for viewing a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to view.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for view for the <see cref="ICalendarEvent"/>.</returns>
        public static ViewDto GetViewEventView(ICalendarEvent calendarEvent, User currentUser)
        {
            var viewDto = default(ViewDto);
            if (calendarEvent.UserCanModify(currentUser))
            {
                viewDto = GetEditCalendarEventView(calendarEvent);
            }
            else
            {
                viewDto = GetViewCalendarEventView(calendarEvent);
            }

            return viewDto;
        }

        /// <summary>
        /// Retrieve the partial view for deleting a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to view.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for view for the <see cref="ICalendarEvent"/>.</returns>
        public static ViewDto GetDeleteEventView(ICalendarEvent calendarEvent, User currentUser)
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
        /// <returns>The data transfer object for viewing a calendar event.</returns>
        private static ViewDto GetViewCalendarEventView(ICalendarEvent calendarEvent)
        {
            var viewModel = new ViewCalendarEventViewModel(calendarEvent);
            return new ViewDto(ViewPartialView, viewModel);
        }

        /// <summary>
        /// Retrieve the view for editing a calendar event.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to retrieve the view for.</param>
        /// <returns>The data transfer object for viewing a calendar event.</returns>
        private static ViewDto GetEditCalendarEventView(ICalendarEvent calendarEvent)
        {
            var viewModel = new UpdateCalendarEventViewModel(calendarEvent);
            return new ViewDto(EditPartialView, viewModel);
        }
    }
}