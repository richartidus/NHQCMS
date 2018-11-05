using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// View model for viewing classifications.
    /// </summary>
    public class ClassificationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationViewModel"/> class.
        /// </summary>
        /// <param name="classifications">The classifications to display.</param>
        public ClassificationViewModel(IEnumerable<ClassificationItemViewModel> classifications)
        {
            Classifications = classifications
                ?? throw new ArgumentNullException(nameof(classifications), "Cannot be null.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public ClassificationViewModel()
        {
        }

        /// <summary>
        /// Gets the classifications to display.
        /// </summary>
        public IEnumerable<ClassificationItemViewModel> Classifications { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}