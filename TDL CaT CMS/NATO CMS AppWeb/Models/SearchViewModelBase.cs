using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class SearchViewModelBase<TSearchHitResult>
    {

        private IEnumerable<TSearchHitResult> m_results = new List<TSearchHitResult>();
        
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public string Title { get; set; }

        [DisplayName("Meeting")]
        public int? MeetingId { get; set; }

        [DisplayName("Originator")]
        public int? OriginatorId { get; set; }

        public SelectList Meetings { get; set; }
        public SelectList Originators { get; set; }

        public IEnumerable<TSearchHitResult> ResultsResults
        {
            get { return m_results; }
            set { m_results = value; }
        }


    }
}