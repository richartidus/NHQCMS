using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;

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
        public DateTime VotingStarted { get; set; }
        [DisplayName("Voting Ended")]
        public DateTime VotingEnded { get; set; }
   
    }
}