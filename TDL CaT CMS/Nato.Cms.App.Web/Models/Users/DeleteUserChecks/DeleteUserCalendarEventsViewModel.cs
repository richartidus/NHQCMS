using System.Collections.Generic;
using System.Linq;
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
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserCalendarEventsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ICalendarEvent"/>(s) that the <see cref="User"/> is the <see cref="ICalendarEvent.Author"/> of.
        /// </summary>
        public IEnumerable<DeleteUserCalendarEventsItemViewModel> CalendarEvents { get; set; }

        /// <summary>
        /// Gets the number of <see cref="ICalendarEvent"/>s that the <see cref="User"/> is the <see cref="ICalendarEvent.Author"/> of.
        /// </summary>
        public int NumberOfCalendarEvents
        {
            get
            {
                var returnResult = 0;
                if (CalendarEvents != null)
                {
                    returnResult = CalendarEvents.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets a value indicating whether to show the <see cref="ICalendarEvent"/>(s) warning panel or not.
        /// </summary>
        public bool ShowPanel
        {
            get
            {
                var returnResult = false;
                if (NumberOfCalendarEvents > 0)
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        public int UserId { get; set; }
    }
}