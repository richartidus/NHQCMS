using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class VotingPeriodIndexViewModel
    {
        public List<Meeting> Meetings { get; set; }
        public string GroupName { get; set; }
        public int GroupId { get; set; }
    }
}