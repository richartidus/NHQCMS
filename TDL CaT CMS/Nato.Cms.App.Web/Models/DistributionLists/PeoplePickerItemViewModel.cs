using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// Represents a selected <see cref="User"/> within a <see cref="PeoplePickerViewModel"/>.
    /// </summary>
    public class PeoplePickerItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PeoplePickerItemViewModel"/> class.
        /// </summary>
        /// <param name="user"><see cref="User"/> this model represents.</param>
        public PeoplePickerItemViewModel(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            Id = user.Id;
            DisplayName = user.DisplayName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PeoplePickerItemViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public PeoplePickerItemViewModel()
        {
        }

        /// <summary>
        /// Gets the ID of the <see cref="User"/>.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the display name of the <see cref="User"/>.
        /// </summary>
        public string DisplayName { get; }
    }
}
