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
    public class ChangeProposalSearchViewModel:SearchViewModelBase<ChangeProposalSearchHitViewModel>
    {

        public ChangeProposalSearchViewModel()
        {
            IncludeSingleDocuments = true;
            IncludeMultiDocuments = true;
            IncludeCompanionSetDocuments = true;
        }


        [DisplayName("SD")]
        public bool IncludeSingleDocuments { get; set; }
        [DisplayName("MD")]
        public bool IncludeMultiDocuments { get; set; }
        [DisplayName("CO")]
        public bool IncludeCompanionSetDocuments { get; set; }

        [DisplayName("Change Proposal Number")]
        public int? ChangeProposalNumber { get; set; }
        
        [DisplayName("Configuration Item")]
        public int? ConfigurationItemId { get; set; }
        [DisplayName("Incorporated In")]
        public int? IncorporatedIn { get; set; }
       
        [DisplayName("Section")]
        public int? SectionId { get; set; }
        
        public SelectList ConfigurationItems { get; set;}
        public SelectList Editions { get; set; }
        public SelectList Sections { get; set; }

        /// <summary>
        /// The ID of the Change Proposal document type, used in link to create a new Change Proposal.
        /// </summary>
        public int ChangeProposalTypeId { get; set; }
    }
}