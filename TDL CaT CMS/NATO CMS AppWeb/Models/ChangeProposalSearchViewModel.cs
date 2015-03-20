using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the change proposal search view
    /// </summary>
    public class ChangeProposalSearchViewModel
    {
        private IEnumerable<ChangeProposalSearchHitViewModel> m_results = new List<ChangeProposalSearchHitViewModel>();

        [DisplayName("SD")]
        public bool IncludeSingleDocuments { get; set; }
        [DisplayName("MD")]
        public bool IncludeMultiDocuments { get; set; }
        [DisplayName("CO")]
        public bool IncludeCompanionSetDocuments { get; set; }

        [DisplayName("Change Proposal Number")]
        public int? ChangeProposalNumber { get; set; }
        [DisplayName("Meeting")]
        public int? MeetingId { get; set; }
        public string Title { get; set; }
        [DisplayName("ConfigurationItem")]
        public int? ConfigurationItemId { get; set; }
        [DisplayName("Incorporated In")]
        public int? IncorporatedIn { get; set; }
        [DisplayName("Originator")]
        public int? OriginatorId { get; set;}
        [DisplayName("Section")]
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