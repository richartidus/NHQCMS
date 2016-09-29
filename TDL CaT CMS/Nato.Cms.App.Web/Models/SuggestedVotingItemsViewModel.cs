using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents the suggested items
    /// </summary>
    public class SuggestedVotingItemsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestedVotingItemsViewModel"/> class.
        /// </summary>
        public SuggestedVotingItemsViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestedVotingItemsViewModel"/> class.
        /// </summary>
        /// <param name="revision">Revision to construct view model with.</param>
        public SuggestedVotingItemsViewModel(Revision revision)
        {
            Name = revision.DocumentNumberForRevision;
            DocId = revision.Id;
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="Document"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="Document"/>.
        /// </summary>
        public int DocId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item is to be added to the <see cref="VotingPeriod"/>.
        /// </summary>
        public bool AddToVotes { get; set; }
    }
}
