using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// Represents a view model for updating a <see cref="ICalendarEvent"/>.
    /// </summary>
    public class UpdateCalendarEventViewModel : NewCalendarEventViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateCalendarEventViewModel"/> class.
        /// </summary>
        /// <remarks>Needed by MVC.</remarks>
        public UpdateCalendarEventViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateCalendarEventViewModel"/> class.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to create the view model with.</param>
        /// <param name="isNatoStaff">Indicates whether the user is NATO staff.</param>
        public UpdateCalendarEventViewModel(ICalendarEvent calendarEvent, bool isNatoStaff)
            : base(isNatoStaff)
        {
            if (calendarEvent == null)
            {
                throw new ArgumentNullException(nameof(calendarEvent), "Calendar Event cannot be null.");
            }

            Id = calendarEvent.Id;
            StartTime = calendarEvent.StartTime;
            EndTime = calendarEvent.EndTime;
            EventType = calendarEvent.EventType;
            Description = calendarEvent.Description;
            Location = calendarEvent.Location;
            Title = calendarEvent.Title;
            IsAllDay = calendarEvent.IsAllDay;
        }

        /// <summary>
        /// Gets or sets the Id of the view model.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Convert the view model to a <see cref="SharePointCalendarEvent"/> domain model.
        /// </summary>
        /// <param name="user">User to construct the domain model with.</param>
        /// <returns>Domain model, constructed from the view model.</returns>
        public override SharePointCalendarEvent ToDomainModel(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }

            return new SharePointCalendarEvent(user, EventType.Value)
            {
                Id = Id,
                StartTime = StartTime,
                EndTime = EndTime,
                Description = Description,
                Location = Location,
                Title = Title,
                IsAllDay = IsAllDay
            };
        }
    }
}