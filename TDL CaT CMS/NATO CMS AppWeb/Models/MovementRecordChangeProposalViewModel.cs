using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class MovementRecordChangeProposalItemViewModel
    {
        /// <summary>
        /// If true, then the Change Proposal is a Single Link change proposal.
        /// </summary>
        public bool IsSingleLink { get; set; }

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
    }
}