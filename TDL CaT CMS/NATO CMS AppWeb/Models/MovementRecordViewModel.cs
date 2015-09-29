using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model that represents a movement record
    /// </summary>
    public class MovementRecordViewModel
    {
        /// <summary>
        /// Id of the current meeting
        /// </summary>
        public int CurrentMeetingId { get; set; }

        /// <summary>
        /// Select list containing meetings 
        /// </summary>
        public SelectList Meetings { get; set; }

        /// <summary>
        /// Title of the document
        /// </summary>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Multi-Document Change Proposal.
        /// </summary>
        public List<MovementRecordMultiDocumentGroupViewModel> MultiDocumentGroups { get; set; }

        /// <summary>
        /// Single Document change proposal.
        /// </summary>
        public List<MovementRecordChangeProposalItemViewModel> SingleDocumentChangeProposals { get; set; }

        /// <summary>
        /// From the Configuration Item Name.
        /// </summary>
        public List<MovementRecordConfigurationItemViewModel> DocumentStandardName { get; set; }

        /// <summary>
        /// View model that represents a movement record
        /// </summary>
        public MovementRecordViewModel()
        {
            MultiDocumentGroups = new List<MovementRecordMultiDocumentGroupViewModel>();
            SingleDocumentChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            DocumentStandardName = new List<MovementRecordConfigurationItemViewModel>();
        }
    }
}