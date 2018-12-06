using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// View model for viewing releasabilities.
    /// </summary>
    public class ReleasabilityViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityViewModel"/> class.
        /// </summary>
        /// <param name="releasabilities">The releasabilities to display.</param>
        public ReleasabilityViewModel(IEnumerable<ReleasabilityItemViewModel> releasabilities)
        {
            Releasabilities = releasabilities
                ?? throw new ArgumentNullException(nameof(releasabilities), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public ReleasabilityViewModel()
        {
        }

        /// <summary>
        /// Gets the releasabilities to display.
        /// </summary>
        public IEnumerable<ReleasabilityItemViewModel> Releasabilities { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}