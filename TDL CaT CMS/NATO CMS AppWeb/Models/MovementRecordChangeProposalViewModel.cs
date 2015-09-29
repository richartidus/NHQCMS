using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Change proposal to be shown in the movement record
    /// </summary>
    public class MovementRecordChangeProposalItemViewModel
    {
        public ChangeProposal ChangeProposal { get; set; }
        
        /// <summary>
        /// Section at the last meeting
        /// </summary>
        public string SectionAtLastMeeting { get; set; }

        /// <summary>
        /// Date of last activity against this change proposal.
        /// </summary>
        public string LastAction { get; set; }
    
        /// <summary>
        /// Current result of the online voting
        /// </summary>
        public string OnlineVotingStatus { get; set; }
    
        /// <summary>
        /// Section of this Change proposal at this meeting
        /// </summary>
        public string LastMovementInMeetingPeriod { get; set; }

    }
}