using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class MovementRecordViewModel
    {
        public int CurrentMeetingId { get; set; }

        public SelectList Meetings { get; set; }

        public string DocumentTitle { get; set; }

        /// <summary>
        /// MD = Multi-Document Change Proposal.
        /// </summary>
        public List<MovementRecordChangeProposalItemViewModel> MDChangeProposals { get; set; }

        /// <summary>
        /// SD = Single Document change proposal.
        /// </summary>
        public List<MovementRecordChangeProposalItemViewModel> SDChangeProposals { get; set; }

        /// <summary>
        /// From the Configuration Item Name.
        /// </summary>
        public List<MovementRecordStandardDocumentViewModel> documentStandardName { get; set; }

        /// <summary>
        /// List of all the unique multi-document names.
        /// </summary>
        public List<int> MultiDocumentNumbers { get; set; }
    }
}