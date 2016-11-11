using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// View model for viewing an event view model.
    /// </summary>
    public class ViewCalendarEventViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewCalendarEventViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to construct the view model with.</param>
        public ViewCalendarEventViewModel(ICalendarEvent calendarEvent)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            ConstructSelf(calendarEvent);
        }

        /// <summary>
        /// Gets or sets the title for the event.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the location for the event.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the description for the event.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the author of the event.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the start time for the event.
        /// </summary>
        [Display(Name = "Start Time")]
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time for the event.
        /// </summary>
        [Display(Name = "End Time")]
        public DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets the event type that has been chosen by the user.
        /// </summary>
        [Display(Name = "Event Type")]
        public string EventType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the event is all day.
        /// </summary>
        public bool IsAllDay { get; set; }

        /// <summary>
        /// Construct the view model from the calendar event provided.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to construct the view model from.</param>
        private void ConstructSelf(ICalendarEvent calendarEvent)
        {
            Title = calendarEvent.Title;
            EventType = calendarEvent.EventType.ToString();
            EndTime = calendarEvent.EndTime;
            StartTime = calendarEvent.StartTime;
            Description = calendarEvent.Description;
            Location = calendarEvent.Location;
            Author = calendarEvent.Author;
            IsAllDay = calendarEvent.IsAllDay;
        }
    }
}