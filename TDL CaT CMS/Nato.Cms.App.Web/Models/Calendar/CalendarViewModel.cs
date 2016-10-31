using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Calendar
{
    /// <summary>
    /// View model for viewing a calendar.
    /// </summary>
    public class CalendarViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarViewModel"/> class.
        /// </summary>
        /// <param name="user">The user viewing the calendar.</param>
        public CalendarViewModel(User user)
        {
            IsNato = user.IsNato();
        }

        /// <summary>
        /// Gets a value indicating whether the user is NATO.
        /// </summary>
        public bool IsNato { get; private set; }

    }
}