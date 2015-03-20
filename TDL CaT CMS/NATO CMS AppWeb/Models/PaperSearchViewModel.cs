using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the paper search view
    /// </summary>
    public class PaperSearchViewModel
    {
        private IEnumerable<PaperSearchHitViewModel> m_results = new List<PaperSearchHitViewModel>();

        public int GroupId { get; set; }
        public string GroupName { get; set; }

        public string Title { get; set; }
        [DisplayName("Meeting")]
        public int? MeetingId { get; set; }
        [DisplayName("Originator")]
        public int? OriginatorId { get; set; }
        [DisplayName("Type")]
        public int? TypeId { get; set; }


        public SelectList Meetings { get; set; }
        public SelectList Originators { get; set; }
        public SelectList Types { get; set; }
        
       

        public IEnumerable<PaperSearchHitViewModel> Results
        {
            get { return m_results; }
            set { m_results = value; }
        }
    }
}