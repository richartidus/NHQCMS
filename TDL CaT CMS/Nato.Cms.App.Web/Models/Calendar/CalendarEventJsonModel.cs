using System;
using System.Runtime.Serialization;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Json view model for a <see cref="BaseCalendarEvent"/>.
    /// </summary>
    [DataContract]
    public class CalendarEventJsonModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarEventJsonModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">Calendar event to construct the view model from.</param>
        public CalendarEventJsonModel(ICalendarEvent calendarEvent)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            ConstructSelf(calendarEvent);
        }

        /// <summary>
        /// Gets or sets the Id of the event.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the Calendar Event.
        /// </summary>
        [DataMember(Name = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the location of the Calendar Event.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the description of the Calendar Event.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time of the Calendar Event.
        /// </summary>
        [DataMember(Name = "start")]
        public DateTimeOffset StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time of the Calendar Event.
        /// </summary>
        [DataMember(Name = "end")]
        public DateTimeOffset EndTime { get; set; }

        /// <summary>
        /// Gets or sets the display value event type of the Calendar Event.
        /// </summary>
        public string EventTypeDisplay { get; set; }

        /// <summary>
        /// Gets or sets the value of the event scope for the Calendar Event.
        /// </summary>
        public CalendarEventScope EventScope { get; set; }

        /// <summary>
        /// Construct the <see cref="CalendarEventJsonModel"/> from a <see cref="BaseCalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The <see cref="BaseCalendarEvent"/> to construct the model from.</param>
        private void ConstructSelf(ICalendarEvent calendarEvent)
        {
            Id = calendarEvent.Id;
            Title = calendarEvent.Title;
            Location = calendarEvent.Location;
            Description = calendarEvent.Description;
            StartTime = calendarEvent.StartTime;
            EndTime = calendarEvent.EndTime;
            EventScope = calendarEvent.EventScope;
            EventTypeDisplay = calendarEvent.EventType.ToString();
        }
    }
}