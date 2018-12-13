using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MilitaryServices
{
    /// <summary>
    /// View model for viewing <see cref="MilitaryService"/>s.
    /// </summary>
    public class MilitaryServiceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceViewModel"/> class.
        /// </summary>
        /// <param name="militaryServices">The military services to display.</param>
        public MilitaryServiceViewModel(IEnumerable<MilitaryServiceItemViewModel> militaryServices)
        {
            MilitaryServices = militaryServices
                ?? throw new ArgumentNullException(nameof(militaryServices), "Cannot be null.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public MilitaryServiceViewModel()
        {
        }

        /// <summary>
        /// Gets the Military Services to display.
        /// </summary>
        public IEnumerable<MilitaryServiceItemViewModel> MilitaryServices { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}