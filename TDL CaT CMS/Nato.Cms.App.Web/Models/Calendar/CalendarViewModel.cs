using System.Collections.Generic;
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
        /// <param name="allGroups">All groups to display in the filter dropdown.</param>
        /// <param name="user">The <see cref="User"/> viewing the calendar.</param>
        /// <param name="canCreateEvents">Whether the user can create events.</param>
        public CalendarViewModel(IEnumerable<Group> allGroups, User user, bool canCreateEvents)
        {
            FilterGroups = GetFilterGroups(allGroups, user);
            IsNato = user.IsNato();
            CanCreateEvents = canCreateEvents;
        }

        /// <summary>
        /// Gets a list of available groups to filter by.
        /// </summary>
        public IEnumerable<SelectListItem> FilterGroups { get; }

        /// <summary>
        /// Gets a value indicating whether the user is NATO.
        /// </summary>
        public bool IsNato { get; }

        /// <summary>
        /// Gets a value indicating whether the user can create calendar events.
        /// </summary>
        public bool CanCreateEvents { get; }

        /// <summary>
        /// Gets a list of groups that the calendar can be filtered by.
        /// </summary>
        /// <param name="allGroups">Possible groups to filter by.</param>
        /// <param name="user">User viewing the calendar.</param>
        /// <returns>List of groups that can be used to filter calendar events.</returns>
        private static IEnumerable<SelectListItem> GetFilterGroups(IEnumerable<Group> allGroups, User user)
        {
            // Get a list of group IDs the user is active in. Used to pre-select groups the user is active in.
            var userActiveGroupIds = user
                .GetActiveGroups()
                .Select(group => group.Id)
                .ToList();

            // Add each group to a list of options, selecting ones which the user is active in.
            return allGroups
                .Select(group => new SelectListItem
                {
                    Text = group.Name,
                    Value = group.Id.ToString(),
                    Selected = userActiveGroupIds.Contains(group.Id)
                })
                .OrderBy(selectListItem => selectListItem.Text);
        }
    }
}