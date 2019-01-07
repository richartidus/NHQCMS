using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single calendar event that the <see cref="User"/> being deleted is the author of.
    /// </summary>
    public class DeleteUserCalendarEventsItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsItemViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to initialize the view model with.</param>
        public DeleteUserCalendarEventsItemViewModel(ICalendarEvent calendarEvent)
        {
            calendarEvent.EnsureNotNull(nameof(calendarEvent));
            EventId = calendarEvent.Id;
            EventTitle = calendarEvent.Title;
            EventStartDate = calendarEvent.StartTime;
            EventEndDate = calendarEvent.EndTime;
            EventType = calendarEvent.EventType.ToString();
            EventAuthor = calendarEvent.Author;
            IsAllDay = calendarEvent.IsAllDay;
        }

        /// <summary>
        /// Gets the Id of the event.
        /// </summary>
        [Required]
        public int? EventId { get; private set; }

        /// <summary>
        /// Gets the event title.
        /// </summary>
        public string EventTitle { get; private set; }

        /// <summary>
        /// Gets the event start date.
        /// </summary>
        public DateTimeOffset EventStartDate { get; private set; }

        /// <summary>
        /// Gets the event end date.
        /// </summary>
        public DateTimeOffset EventEndDate { get; private set; }

        /// <summary>
        /// Gets the event type.
        /// </summary>
        public string EventType { get; private set; }

        /// <summary>
        /// Gets the event author name.
        /// </summary>
        public string EventAuthor { get; private set; }

        /// <summary>
        /// Gets a value indicating whether event is all day or not.
        /// </summary>
        public bool IsAllDay { get; private set; }
    }
}