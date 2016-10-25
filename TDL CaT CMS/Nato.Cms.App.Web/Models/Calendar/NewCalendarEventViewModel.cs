using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// View model representing a <see cref="BaseCalendarEvent"/>
    /// </summary>
    public class NewCalendarEventViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewCalendarEventViewModel"/> class.
        /// </summary>
        public NewCalendarEventViewModel()
        {
            EventTypes = new List<CalendarEventType>()
            {
                CalendarEventType.Leave,
                CalendarEventType.Sick,
                CalendarEventType.TDY
            };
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
        /// Gets or sets the start time for the event.
        /// </summary>
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time for the event.
        /// </summary>
        public DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets the event type that has been chosen by the user.
        /// </summary>
        [Required]
        public CalendarEventType? EventType { get; set; }

        /// <summary>
        /// Gets or sets the select list of the <see cref="CalendarEventType"/> options available.
        /// </summary>
        public IEnumerable<CalendarEventType> EventTypes { get; set; }
    }
}