using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a Revision Voting Period.
    /// </summary>
    public class RevisionVotingPeriodViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodViewModel"/> class.
        /// </summary>
        public RevisionVotingPeriodViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionVotingPeriodViewModel"/> class.
        /// </summary>
        /// <param name="revisionVotingPeriodLink">Revision Voting Period Link to convert to a view model.</param>
        public RevisionVotingPeriodViewModel(RevisionVotingPeriodLink revisionVotingPeriodLink)
        {
            RevisionVotingPeriodLinkId = revisionVotingPeriodLink.Id;
            DocumentId = revisionVotingPeriodLink.Revision.Document.Id;
            ChangeProposalNumber = revisionVotingPeriodLink.Revision.DocumentNumberForRevision;
            RevisionNumber = revisionVotingPeriodLink.Revision.RevisionNumber;
            VotingStarted = revisionVotingPeriodLink.Start;
            VotingEnded = revisionVotingPeriodLink.End;
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RevisionVotingPeriodLink"/>.
        /// </summary>
        public int RevisionVotingPeriodLinkId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Document"/>.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="ChangeProposal"/>.
        /// </summary>
        [DisplayName("Change Proposal")]
        public string ChangeProposalNumber { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Revision"/> number.
        /// </summary>
        [DisplayName("Revision Number")]
        public int RevisionNumber { get; set; }

        /// <summary>
        /// Gets or sets the time that the voting started.
        /// </summary>
        [DisplayName("Voting Started")]
        public DateTimeOffset VotingStarted { get; set; }

        /// <summary>
        /// Gets or sets the time that the voting ended.
        /// </summary>
        [DisplayName("Voting Ended")]
        public DateTimeOffset VotingEnded { get; set; }
    }
}
