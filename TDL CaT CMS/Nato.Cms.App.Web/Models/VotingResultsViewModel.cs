using Nato.Cms.Domain.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for voting results.
    /// </summary>
    public class VotingResultsViewModel
    {
        /// <summary>
        /// Gets or sets the <see cref="Group"/> identifier.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> name.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="VotingPeriod"/> identifier.
        /// </summary>
        public int VotingPeriodId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether only active voting entities are displayed.
        /// </summary>
        [DisplayName("Only Show Active Voting Entities")]
        public bool OnlyShowActiveVotingEntities { get; set; } = false;

        /// <summary>
        /// Gets or sets selected <see cref="VotingPeriod"/>.
        /// </summary>
        public VotingPeriodViewModel VotingPeriod { get; set; }

        /// <summary>
        /// Gets or sets available <see cref="VotingPeriod"/>s to choose from.
        /// </summary>
        [DisplayName("Voting Period")]
        public SelectList AvailableVotingPeriods { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="VoteResultsViewModel"/>.
        /// </summary>
        public ICollection<VoteResultsViewModel> Results { get; set; } = new List<VoteResultsViewModel>();
    }
}
