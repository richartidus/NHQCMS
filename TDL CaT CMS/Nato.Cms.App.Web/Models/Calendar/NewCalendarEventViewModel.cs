using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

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
            var currentTime = DateTimeOffset.UtcNow;
            StartTime = currentTime.RoundDownMinutes(30);
            EndTime = StartTime.AddMinutes(30);
        }

        /// <summary>
        /// Gets or sets the title for the event.
        /// </summary>
        [Required]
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
        /// Gets or sets a value indicating whether the event is an all-day event.
        /// </summary>
        [Display(Name = "All Day Event")]
        public bool IsAllDay { get; set; }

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
        [Required]
        [Display(Name = "Event Type")]
        public CalendarEventType? EventType { get; set; }

        /// <summary>
        /// Gets the select list of the <see cref="CalendarEventType"/> options available.
        /// </summary>
        public SelectList EventTypes => ConstructEventTypesSelectList();

        /// <summary>
        /// Convert the view model to a <see cref="SharePointCalendarEvent"/> domain model.
        /// </summary>
        /// <param name="user">User to construct the domain model with.</param>
        /// <returns>Domain model, constructed from the view model.</returns>
        public virtual SharePointCalendarEvent ToDomainModel(User user)
        {
            return new SharePointCalendarEvent(user, EventType.Value)
            {
                StartTime = StartTime,
                EndTime = EndTime,
                Description = Description,
                Location = Location,
                Title = Title,
                IsAllDay = IsAllDay
            };
        }

        /// <summary>
        /// Construct the <see cref="SelectList"/> for the <see cref="CalendarEventType"/>s available.
        /// </summary>
        /// <returns>Select list for the <see cref="CalendarEventType"/>s available.</returns>
        private SelectList ConstructEventTypesSelectList()
        {
            var eventTypes = new List<CalendarEventType>()
            {
                CalendarEventType.Leave,
                CalendarEventType.Sick,
                CalendarEventType.TDY
            };

            return WebEnumHelper.GetSelectListFromEnumList(eventTypes);
        }
    }
}