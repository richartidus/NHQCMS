using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class MovementRecordChangeProposalItemViewModel
    {
        /// <summary>
        /// e.g. SL-1159-5516-USA-M54-R5
        /// </summary>
        public string ChangeProposalNumber { get; set; }

        /// <summary>
        /// e.g. B
        /// </summary>
        public string SectionAtLastMeeting { get; set; }

        /// <summary>
        /// e.g. 27-Oct-2014
        /// </summary>
        public string LastAction { get; set; }

        /// <summary>
        /// DLCP Title e.g. J12.4 R/C and TN, Addressee Corrections
        /// </summary>
        public string ChangeProposalTitle { get; set; }

        public string OnlineVotingStatus { get; set; }

        public List<MovementRecordCommentSheetViewModel> CommentSheets { get; set; }

        public string LastMovementInMeetingPeriod { get; set; }

        public string ConfigurationItemName { get; set; }

        // multi-document number.
        public int MDNumber { get; set; }

        /// <summary>
        /// The path to the document that the Change Proposal is being raised against.
        /// </summary>
        public string DocumentUrl { get; set; }
    }
}