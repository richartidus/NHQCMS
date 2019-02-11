using System;
using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for a <see cref="Branch"/>
    /// </summary>
    public class BranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <param name="branches">The <see cref="Branch"/>es to build the view model with.</param>
        public BranchViewModel(IEnumerable<BranchItemViewModel> branches)
        {
            branches.EnsureNotNull(nameof(branches));

            Branches = branches
                ?? throw new ArgumentNullException(nameof(branches), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor required by EF for model binding.
        /// </remarks>
        public BranchViewModel()
        {
        }

        /// <summary>
        /// Gets the <see cref="Branch"/>es.
        /// </summary>
        public IEnumerable<BranchItemViewModel> Branches { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> is a super user or not.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}