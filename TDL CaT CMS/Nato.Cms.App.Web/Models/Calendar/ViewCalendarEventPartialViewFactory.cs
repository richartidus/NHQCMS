using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Factory for constructing a partial view for viewing a <see cref="ICalendarEvent"/>.
    /// </summary>
    public static class ViewCalendarEventPartialViewFactory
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
        /// Retrieve the partial view for viewing a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to view.</param>
        /// <param name="currentUser">The user viewing the event.</param>
        /// <returns>The data transfer object for view for the <see cref="ICalendarEvent"/>.</returns>
        public static ViewDto GetViewForEvent(ICalendarEvent calendarEvent, User currentUser)
        {
            var viewDto = default(ViewDto);
            if (calendarEvent.UserCanEdit(currentUser))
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