using Nato.Cms.Domain.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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

        /// <summary>
        /// Gets or sets a value indicating whether to show only active voting entities.
        /// </summary>
        [DisplayName("Show Only Active Voting Entities")]
        public bool ShowOnlyActiveVotingEntities { get; set; } = false;

        /// <summary>
        /// Get Voting Entities from all the results
        /// </summary>
        /// <param name="onlyActive"></param>
        /// <returns></returns>
        public Dictionary<int, string> GetVotingEntities()
        {
            if (ShowOnlyActiveVotingEntities)
            {
                return Results.First().VotingEntities
                    .Where(ve => Results.Any(r => r.Votes.Keys.Contains(ve.Key)))
                    .ToDictionary(ve => ve.Key, ve => ve.Value);
            }
            else
            {
                return Results.First().VotingEntities;
            }
        }
    }
}
