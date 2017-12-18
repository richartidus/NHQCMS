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
        /// The Css class that is applied when the event is an all-day event.
        /// </summary>
        private const string AllDayEventCssClass = "all-day-event";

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
        [DataMember(Name = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the group.
        /// </summary>
        [DataMember(Name = "groupId")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the title of the Calendar Event.
        /// </summary>
        [DataMember(Name = "title")]
        public string Title { get; set; }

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
        /// Gets or sets the value of the event scope for the Calendar Event.
        /// </summary>
        [DataMember(Name = "eventScope")]
        public CalendarEventScope EventScope { get; set; }

        /// <summary>
        /// Gets or sets the value of the event type for the Calendar Event.
        /// </summary>
        [DataMember(Name = "eventType")]
        public CalendarEventType EventType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the event is an all day event.
        /// </summary>
        [DataMember(Name = "allDay")]
        public bool IsAllDay { get; set; }

        /// <summary>
        /// Gets or sets a value of the css class for the event.
        /// </summary>
        [DataMember(Name = "className")]
        public string CssClasses { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the CSS background color value for an event.
        /// </summary>
        [DataMember(Name = "textColor")]
        public string TextColor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the CSS color value for an event.
        /// </summary>
        [DataMember(Name = "color")]
        public string Color { get; set; }

        /// <summary>
        /// Construct the <see cref="CalendarEventJsonModel"/> from a <see cref="BaseCalendarEvent"/>.
        /// </summary>
        /// <param name="calendarEvent">The <see cref="BaseCalendarEvent"/> to construct the model from.</param>
        private void ConstructSelf(ICalendarEvent calendarEvent)
        {
            Id = calendarEvent.Id;
            GroupId = calendarEvent.GroupId;
            Title = calendarEvent.Title;
            EventScope = calendarEvent.EventScope;
            EventType = calendarEvent.EventType;
            StartTime = calendarEvent.StartTime;

            // A day is added in the case of all day events. See https://fullcalendar.io/docs/event_data/Event_Object/.
            EndTime = calendarEvent.IsAllDay ? calendarEvent.EndTime.AddDays(1) : calendarEvent.EndTime;
            IsAllDay = calendarEvent.IsAllDay;
            CssClasses = calendarEvent.IsAllDay ? AllDayEventCssClass : string.Empty;
            AssignColours(calendarEvent.EventType);
        }

        /// <summary>
        /// Assign the correct colour to the event.
        /// </summary>
        /// <param name="eventType">Event type to assign the colour to.</param>
        private void AssignColours(CalendarEventType eventType)
        {
            switch (eventType)
            {
                case CalendarEventType.Leave:
                    Color = "#87cefa"; // Light Blue
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.Sick:
                    Color = "#ff7c7c"; // Light Red
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.TDY:
                    Color = "#ffad33"; // Light Amber
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.Meeting:
                    Color = "#99e599"; // Light Green
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.ExternalMeeting:
                    Color = "lightsteelblue";
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.ExternalVisit:
                    Color = "lightsalmon";
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.ExternalConference:
                    Color = "lightpink";
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.ExternalExercise:
                    Color = "lightgray";
                    TextColor = "#000000"; // Black
                    break;
                case CalendarEventType.ExternalHoliday:
                    Color = "antiquewhite";
                    TextColor = "#000000"; // Black
                    break;

            }
        }
    }
}