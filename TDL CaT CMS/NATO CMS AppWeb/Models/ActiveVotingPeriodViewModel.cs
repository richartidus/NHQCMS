using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class ActiveVotingPeriodViewModel
    {
        public Dictionary<int,DocumentFile> Documents { get; set; }
        public List<Movement> Movements { get; set; }
    }
}