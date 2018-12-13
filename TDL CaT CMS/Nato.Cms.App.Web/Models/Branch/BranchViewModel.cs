using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Branch
{
    /// <summary>
    /// View model for viewing branches.
    /// </summary>
    public class BranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <param name="branches">The branches to be displayed.</param>
        public BranchViewModel(IEnumerable<BranchItemViewModel> branches)
        {
            Branches = branches
                ?? throw new ArgumentNullException(nameof(branches), "Cannot be null.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <remarks>Used by EF for model binding.</remarks>
        public BranchViewModel()
        {
        }

        /// <summary>
        /// Gets the branches to be displayed.
        /// </summary>
        public IEnumerable<BranchItemViewModel> Branches { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}