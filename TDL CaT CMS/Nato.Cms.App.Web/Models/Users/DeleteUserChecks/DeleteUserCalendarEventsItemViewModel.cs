using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="ICalendarEvent"/> that the <see cref="User"/> being deleted is the <see cref="ICalendarEvent.Author"/> of.
    /// </summary>
    public class DeleteUserCalendarEventsItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsItemViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">The <see cref="Calendar"/> to initialize the <see cref="DeleteUserCalendarEventsItemViewModel"/> with.</param>
        public DeleteUserCalendarEventsItemViewModel(DeleteUserCalendarEventItemRequest calendarEvent)
        {
            calendarEvent.EnsureNotNull(nameof(calendarEvent));
            EventId = calendarEvent.EventId;
            EventTitle = calendarEvent.EventTitle;
            EventStartDate = calendarEvent.EventStartDate;
            EventEndDate = calendarEvent.EventEndDate;
            EventType = calendarEvent.EventType;
            EventAuthor = calendarEvent.EventAuthor;
            IsAllDay = calendarEvent.IsAllDay;
        }

        /// <summary>
        /// Gets the Id of the <see cref="ICalendarEvent"/>.
        /// </summary>
        [Required]
        public int? EventId { get; private set; }

        /// <summary>
        /// Gets the <see cref="ICalendarEvent.Title"/>.
        /// </summary>
        public string EventTitle { get; private set; }

        /// <summary>
        /// Gets the <see cref="ICalendarEvent.StartTime"/>.
        /// </summary>
        public DateTimeOffset EventStartDate { get; private set; }

        /// <summary>
        /// Gets the <see cref="ICalendarEvent.EndTime"/>.
        /// </summary>
        public DateTimeOffset EventEndDate { get; private set; }

        /// <summary>
        /// Gets the <see cref="ICalendarEvent.EventType"/>.
        /// </summary>
        public string EventType { get; private set; }

        /// <summary>
        /// Gets the event <see cref="ICalendarEvent.Author"/>.
        /// </summary>
        public string EventAuthor { get; private set; }

        /// <summary>
        /// Gets a value indicating whether event is all day or not.
        /// </summary>
        public bool IsAllDay { get; private set; }
    }
}