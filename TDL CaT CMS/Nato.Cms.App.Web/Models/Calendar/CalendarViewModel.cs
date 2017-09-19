using System.Linq;
using System.Web.Mvc;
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
        /// <param name="user">The <see cref="User"/> viewing the calendar.</param>
        public CalendarViewModel(User user)
        {
            AvailableGroups = new SelectList(
                user.GetActiveGroups().OrderBy(group => group.Name),
                nameof(Group.Id),
                nameof(Group.Name));
            IsNato = user.IsNato();
        }

        /// <summary>
        /// Gets a list of available parent groups for the group being edited.
        /// </summary>
        public SelectList AvailableGroups { get; }

        /// <summary>
        /// Gets a value indicating whether the user is NATO.
        /// </summary>
        public bool IsNato { get; }
    }
}