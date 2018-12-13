using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Nations
{
    /// <summary>
    /// View model for viewing <see cref="Nation"/>s.
    /// </summary>
    public class NationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NationViewModel"/> class.
        /// </summary>
        /// <param name="nations">The nations to display.</param>
        public NationViewModel(IEnumerable<NationItemViewModel> nations)
        {
            Nations = nations
                ?? throw new ArgumentNullException(nameof(nations), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NationViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public NationViewModel()
        {
        }

        /// <summary>
        /// Gets the nations to display.
        /// </summary>
        public IEnumerable<NationItemViewModel> Nations { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}