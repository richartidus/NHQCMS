using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Communities
{
    /// <summary>
    /// View model for viewing communities.
    /// </summary>
    public class CommunityViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityViewModel"/> class.
        /// </summary>
        /// <param name="communities">The communities to display.</param>
        public CommunityViewModel(IEnumerable<CommunityItemViewModel> communities)
        {
            Communities = communities
                ?? throw new ArgumentNullException(nameof(communities), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public CommunityViewModel()
        {
        }

        /// <summary>
        /// Gets the communities to display.
        /// </summary>
        public IEnumerable<CommunityItemViewModel> Communities { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}