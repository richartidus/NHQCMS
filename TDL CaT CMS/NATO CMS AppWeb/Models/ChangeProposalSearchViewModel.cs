using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class ChangeProposalSearchViewModel
    {
        private IEnumerable<ChangeProposalSearchHitViewModel> m_results;

        public bool IncludeSingleDocuments { get; set; }
        public bool IncludeMultiDocuments { get; set; }
        public bool IncludeCompanionSetDocuments { get; set; }

        public int? ChangeProposalNumber { get; set; }
        public int? MeetingId { get; set; }
        public string Title { get; set; }
        public int? ConfigurationItemId { get; set; }
        public int? IncorporatedIn { get; set; }
        public int? OriginatorId { get; set;}
        public int? SectionId { get; set; }

        public SelectList Meetings { get; set; }
        public SelectList ConfigurationItems { get; set;}
        public SelectList Editions { get; set; }
        public SelectList Originators { get; set; }
        public SelectList Sections { get; set; }
    


        public IEnumerable<ChangeProposalSearchHitViewModel> Results
        {
            get { return m_results; }
            set { m_results = value; }
        }
    }
}