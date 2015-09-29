using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Change proposal to be shown in the movement record
    /// </summary>
    public class MovementRecordChangeProposalItemViewModel
    {
        /// <summary>
        /// e.g. SL-1159-5516-USA-M54-R5
        /// </summary>
        public string ChangeProposalNumber { get; set; }

        /// <summary>
        /// Section at the last meeting
        /// </summary>
        public string SectionAtLastMeeting { get; set; }

        /// <summary>
        /// Date of last activity against this change proposal.
        /// </summary>
        public string LastAction { get; set; }

        /// <summary>
        /// DLCP Title e.g. J12.4 R/C and TN, Addressee Corrections
        /// </summary>
        public string ChangeProposalTitle { get; set; }

        /// <summary>
        /// Current result of the online voting
        /// </summary>
        public string OnlineVotingStatus { get; set; }

        /// <summary>
        /// Comments made against this change proposal
        /// </summary>
        public List<MovementRecordCommentSheetViewModel> CommentSheets { get; set; }

        /// <summary>
        /// Section of this Change proposal at this meeting
        /// </summary>
        public string LastMovementInMeetingPeriod { get; set; }

        /// <summary>
        /// Name of the configuration this is in
        /// </summary>
        public string ConfigurationItemName { get; set; }

        /// <summary>
        /// Agenda order of the configuration item the change proposal has been raised against
        /// </summary>
        public int ConfigurationItemOrder { get; set; }

        /// <summary>
        /// Number component of the change proposal
        /// </summary>
        public int Number { get; set; }
    
        // multi-document number.
        public int MDNumber { get; set; }

        /// <summary>
        /// The path to the document that the Change Proposal is being raised against.
        /// </summary>
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Change proposal to be shown in the movement record
        /// </summary>
        public MovementRecordChangeProposalItemViewModel()
        {
            CommentSheets = new List<MovementRecordCommentSheetViewModel>();   
        }
    }
}