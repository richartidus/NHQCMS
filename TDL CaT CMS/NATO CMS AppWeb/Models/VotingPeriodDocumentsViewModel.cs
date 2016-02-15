using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class VotingPeriodDocumentsViewModel
    {
        public VotingPeriodViewModel VotingPeriod { get; set; }
        public List<RevisionVotingPeriodViewModel> Documents { get; set; }
    }
}