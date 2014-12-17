using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class VoteResultsViewModel
    {
        [DisplayName("DLCP Number")]
        public string DlcpNumber { get; set; }

        public int DocId { get; set; }

        [DisplayName("Section")]
        public string SectionName { get; set; }

        public Dictionary<int,Movement> Votes { get; set; }

        public Dictionary<int, string> Nations { get; set; }
    }
}