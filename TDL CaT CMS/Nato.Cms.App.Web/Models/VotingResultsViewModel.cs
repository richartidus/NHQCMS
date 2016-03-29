using System.Collections.Generic;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    public class VotingResultsViewModel
    {
        public string GroupName { get; set; }

        public int GroupId { get; set; }

        [DisplayName("Select Voting Period")]
        public List<VotingPeriodViewModel> Periods { get; set; }

        public List<VoteResultsViewModel> Results { get; set; }
    }
}
