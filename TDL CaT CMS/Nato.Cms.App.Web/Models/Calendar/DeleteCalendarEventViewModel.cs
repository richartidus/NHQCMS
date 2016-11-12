using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// View model for deleteing a <see cref="ICalendarEvent"/>.
    /// </summary>
    public class DeleteCalendarEventViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteCalendarEventViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to construct the view model with.</param>
        public DeleteCalendarEventViewModel(ICalendarEvent calendarEvent)
        {
            Id = calendarEvent.Id;
            Title = calendarEvent.Title;
            StartTime = calendarEvent.StartTime;
            EndTime = calendarEvent.EndTime;
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ICalendarEvent"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Title of the <see cref="ICalendarEvent"/>.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the start time of the <see cref="ICalendarEvent"/>.
        /// </summary>
        [Display(Name = "Start Time")]
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the <see cref="ICalendarEvent"/>.
        /// </summary>
        [Display(Name = "End Time")]
        public DateTimeOffset EndTime { get; set; }

    }
}