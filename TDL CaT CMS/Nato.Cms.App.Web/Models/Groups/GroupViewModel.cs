using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Groups
{
    /// <summary>
    /// View model for viewing groups.
    /// </summary>
    public class GroupViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupViewModel"/> class.
        /// </summary>
        /// <param name="groups">The groups to display.</param>
        public GroupViewModel(IEnumerable<GroupItemViewModel> groups)
        {
            Groups = groups
                ?? throw new ArgumentNullException(nameof(groups), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public GroupViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the groups to display.
        /// </summary>
        public IEnumerable<GroupItemViewModel> Groups { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}