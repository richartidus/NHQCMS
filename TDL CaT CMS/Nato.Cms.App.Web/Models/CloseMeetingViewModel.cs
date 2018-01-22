using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.CloseMeeting;
using Nato.Cms.App.Web.Models.Interfaces;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    public class CloseMeetingViewModel : INewMeetingDateViewModel
    {
        /// <summary>
        /// Gets or sets any Action Items that have deadlines before the close date.
        /// </summary>
        public IEnumerable<RecordActionItemPartialItemViewModel> ActionItemsWithDeadlinesBeforeMeetingClosedDate { get; set; }

        public bool AllReportActionsClosed { get; set; }

        public bool ANewMeetingHasBeenOpened { get; set; }

        public Meeting Meeting { get; set; }

        public int MeetingId { get; set; }

        public int NewMeetingNumber { get; set; }

        public int NewMeetingId { get; set; }

        public int Id { get; set; }

        public string EndDate { get; set; }

        public List<string> Errors => new List<string>();

        public bool DateValidationError { get; set; }

        public VotingPeriod VotingPeriod { get; set; }

        [Display(Name = "Voting Period Start Date")]
        public DateTimeOffset VotingPeriodStartDate { get; set; }

        [Required]
        [Display(Name = "Voting Period End Date")]
        public DateTimeOffset VotingPeriodEndDate { get; set; }

        [Required]
        [Display(Name = "Document Voting Association End Date")]
        public DateTimeOffset VotingAssociationEndDate { get; set; }

        /// <summary>
        /// Gets a value indicating whether the meeting can be closed.
        /// </summary>
        public bool CanClose => AllReportActionsClosed &&
            ANewMeetingHasBeenOpened &&
            ChangeProposalsWithNoMovementsThisMeeting.ToList().Any() == false &&
            ActionItemsWithDeadlinesBeforeMeetingClosedDate.ToList().Any() == false;

        /// <summary>
        /// Contains a list of all the change proposals without a Movement Record for
        /// the meeting that is about to be closed.
        /// </summary>
        public IEnumerable<ChangeProposal> ChangeProposalsWithNoMovementsThisMeeting { get; set; }

        /// <summary>
        /// Contains a list of document numbers that will change when the meeting is closed.
        /// </summary>
        public IEnumerable<DocumentNumberChangeViewModel> DocumentNumberChanges { get; set; }
    }
}
