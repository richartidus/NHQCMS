using System;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    public class RevisionVotingPeriodViewModel
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }

        [DisplayName("Change Proposal")]
        public string ChangeProposalNumber { get; set; }

        [DisplayName("Revision Number")]
        public int RevisionNumber { get; set; }

        [DisplayName("Voting Started")]
        public DateTimeOffset VotingStarted { get; set; }

        [DisplayName("Voting Ended")]
        public DateTimeOffset VotingEnded { get; set; }
    }
}
