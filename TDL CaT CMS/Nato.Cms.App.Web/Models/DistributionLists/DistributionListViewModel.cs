using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model for viewing distribution lists.
    /// </summary>
    public class DistributionListViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListViewModel"/> class.
        /// </summary>
        /// <param name="distributionLists">The distribution lists to display.</param>
        public DistributionListViewModel(IEnumerable<DistributionListItemViewModel> distributionLists)
        {
            DistributionLists = distributionLists
                ?? throw new ArgumentNullException(nameof(distributionLists), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DistributionListViewModel()
        {
        }

        /// <summary>
        /// Gets the distribution lists to display.
        /// </summary>
        public IEnumerable<DistributionListItemViewModel> DistributionLists { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}