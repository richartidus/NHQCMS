using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// View model that represents a movement record
    /// </summary>
    public class MovementRecordViewModel
    {
        /// <summary>
        /// View model that represents a movement record
        /// </summary>
        public MovementRecordViewModel()
        {
            MultiDocumentGroups = new List<MovementRecordMultiDocumentGroupViewModel>();
            SingleDocumentChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
        }

        /// <summary>
        /// Id of the current meeting
        /// </summary>
        public int CurrentMeetingId { get; set; }

        /// <summary>
        /// Meeting the record is for
        /// </summary>
        public Meeting Meeting { get; set; }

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
    }
}
