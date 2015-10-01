using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class CloseMeetingViewModel
    {
        public bool AllReportActionsClosed { get; set; }

        public bool ANewMeetingHasBeenOpened { get; set; }

        public Meeting Meeting { get; set; }

        public int MeetingId { get; set; }

        public int NewMeetingNumber { get; set; }

        public int NewMeetingId { get; set; }

        public int Id { get; set; }

        public string EndDate { get; set; }

        public List<string> Error { get; set; }

        public bool DateValidationError { get; set; }

        public VotingPeriod VotingPeriod { get; set; }

        [Display(Name = "Voting Period Start Date")]
        public string VotingPeriodStartDate { get; set; }

        [Required]
        [Display(Name = "Voting Period End Date")]
        public string VotingPeriodEndDate { get; set; }

        [Required]
        [Display(Name = "Document Voting Association Stop Date")]
        public string DocumentVotingAssociationStopDate { get; set; }

        /// <summary>
        /// Contains a list of all the change proposals without a Movement Record for 
        /// the meeting that is about to be closed.
        /// </summary>
        public IEnumerable<ChangeProposal> ChangeProposalsWithNoMovementsThisMeeting { get; set; }
    }
}