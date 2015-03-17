using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class PaperSearchViewModel
    {
        private IEnumerable<PaperSearchHitViewModel> m_results = new List<PaperSearchHitViewModel>();

        public int GroupId { get; set; }
        public string GroupName { get; set; }

        public string Title { get; set; }
        [DisplayName("Meeting")]
        public int MeetingId { get; set; }
        [DisplayName("Originator")]
        public int OriginatorId { get; set; }
        public int Type { get; set; }
    
        public IEnumerable<PaperSearchHitViewModel> Results
        {
            get { return m_results; }
            set { m_results = value; }
        }
    }
}