using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model for viewing users.
    /// </summary>
    public class UserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserViewModel"/> class.
        /// </summary>
        /// <param name="users">The users to display.</param>
        public UserViewModel(IEnumerable<UserRowViewModel> users)
        {
            Users = users
                ?? throw new ArgumentNullException(nameof(users), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public UserViewModel()
        {
        }

        /// <summary>
        /// Gets the users to display.
        /// </summary>
        public IEnumerable<UserRowViewModel> Users { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}