using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.NatoAgencies
{
    /// <summary>
    /// View model for viewing all the <see cref="NatoAgency"/>s.
    /// </summary>
    public class NatoAgencyViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyViewModel"/> class.
        /// </summary>
        /// <param name="agencies">The agencies to display.</param>
        public NatoAgencyViewModel(IEnumerable<NatoAgencyItemViewModel> agencies)
        {
            Agencies = agencies
                ?? throw new ArgumentNullException(nameof(agencies), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public NatoAgencyViewModel()
        {
        }

        /// <summary>
        /// Gets the agencies to display.
        /// </summary>
        public IEnumerable<NatoAgencyItemViewModel> Agencies { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}