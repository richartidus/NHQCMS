using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.NatoRankTitles
{
    /// <summary>
    /// View model for viewing NATO Rank Titles.
    /// </summary>
    public class NatoRankTitleViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleViewModel"/> class.
        /// </summary>
        /// <param name="ranksAndTitles">The ranks and titles to display.</param>
        public NatoRankTitleViewModel(IEnumerable<NatoRankTitleItemViewModel> ranksAndTitles)
        {
            RanksAndTitles = ranksAndTitles
                ?? throw new ArgumentNullException(nameof(ranksAndTitles), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public NatoRankTitleViewModel()
        {
        }

        /// <summary>
        /// Gets the ranks and titles to display.
        /// </summary>
        public IEnumerable<NatoRankTitleItemViewModel> RanksAndTitles { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}