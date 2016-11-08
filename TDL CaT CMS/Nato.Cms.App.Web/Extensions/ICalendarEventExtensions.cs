using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="ICalendarEvent"/> interface.
    /// </summary>
    public static class ICalendarEventExtensions
    {
        /// <summary>
        /// Return an enumerable of <see cref="CalendarEventJsonModel"/>s.
        /// </summary>
        /// <param name="calendarEvents"><see cref="ICalendarEvent"/> entities to convert to <see cref="CalendarEventJsonModel"/>.</param>
        /// <returns>Enumerable of <see cref="CalendarEventJsonModel"/>.</returns>
        public static IEnumerable<CalendarEventJsonModel> ToJson(this IEnumerable<ICalendarEvent> calendarEvents)
        {
            return calendarEvents.Select(calendarEvent => new CalendarEventJsonModel(calendarEvent));
        }
    }
}