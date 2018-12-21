using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - calendar events warning.
    /// </summary>
    public class DeleteUserCalendarEventsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsViewModel"/> class.
        /// </summary>
        public DeleteUserCalendarEventsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ICalendarEvent"/>(s) that the <see cref="User"/> created.
        /// </summary>
        public IEnumerable<ICalendarEvent> CalendarEvents { get; set; }

        /// <summary>
        /// Gets or sets the number of <see cref="ICalendarEvent"/>s that the <see cref="User"/> created.
        /// </summary>
        public int NumberOfCalendarEvents { get; set; }

        /// <summary>
        /// Gets or sets the id of the <see cref="User"/> being deleted.
        /// </summary>
        public int UserId { get; set; }
    }
}