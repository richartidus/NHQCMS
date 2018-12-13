using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.NatoBodies
{
    /// <summary>
    /// View model for viewing Nato bodies.
    /// </summary>
    public class NatoBodyViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyViewModel"/> class.
        /// </summary>
        /// <param name="bodies">The nato bodies to display.</param>
        public NatoBodyViewModel(IEnumerable<NatoBodyItemViewModel> bodies)
        {
            Bodies = bodies
                ?? throw new ArgumentNullException(nameof(bodies), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public NatoBodyViewModel()
        {
        }

        /// <summary>
        /// Gets the nato bodies to display.
        /// </summary>
        public IEnumerable<NatoBodyItemViewModel> Bodies { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}