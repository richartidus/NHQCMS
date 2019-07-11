using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.CloseMeeting;
using Nato.Cms.App.Web.Models.Interfaces;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for closing a <see cref="Meeting"/>.
    /// </summary>
    public class CloseMeetingViewModel : INewMeetingDateViewModel
    {
        /// <summary>
        /// Gets or sets any Action Items that have deadlines before the close date.
        /// </summary>
        public IEnumerable<RecordActionItemPartialItemViewModel> ActionItemsWithDeadlinesBeforeMeetingClosedDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all report actions have been closed or not.
        /// </summary>
        public bool AllReportActionsClosed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a new <see cref="Meeting"/> has been opened or not
        /// </summary>
        public bool ANewMeetingHasBeenOpened { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the number of the new <see cref="Meeting"/>.
        /// </summary>
        public int NewMeetingNumber { get; set; }

        /// <summary>
        /// Gets or sets the Id of the new <see cref="Meeting"/>.
        /// </summary>
        public int NewMeetingId { get; set; }

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets a list of errors.
        /// </summary>
        public List<string> Errors => new List<string>();

        /// <summary>
        /// Gets or sets a value indicating whether there has been a date validation error or not.
        /// </summary>
        public bool DateValidationError { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="VotingPeriod"/>.
        /// </summary>
        public VotingPeriod VotingPeriod { get; set; }

        /// <summary>
        /// Gets or sets the voting period start date.
        /// </summary>
        [Display(Name = "Voting Period Start Date")]
        public DateTimeOffset VotingPeriodStartDate { get; set; }

        /// <summary>
        /// Gets or sets the voting period end date.
        /// </summary>
        [Required]
        [Display(Name = "Voting Period End Date")]
        public DateTimeOffset VotingPeriodEndDate { get; set; }

        /// <summary>
        /// Gets or sets the voting association end date.
        /// </summary>
        [Required]
        [Display(Name = "Document Voting Association End Date")]
        public DateTimeOffset VotingAssociationEndDate { get; set; }

        /// <summary>
        /// Gets a value indicating whether the meeting can be closed.
        /// </summary>
        public bool CanClose => AllReportActionsClosed &&
            ANewMeetingHasBeenOpened &&
            ChangeProposalsWithNoMovementsThisMeeting.Any() == false &&
            ActionItemsWithDeadlinesBeforeMeetingClosedDate.Any() == false;

        /// <summary>
        /// Gets or sets a list of all the change proposals without a Movement Record for
        /// the meeting that is about to be closed.
        /// </summary>
        public IEnumerable<ChangeProposal> ChangeProposalsWithNoMovementsThisMeeting { get; set; }

        /// <summary>
        /// Gets or sets a list of document numbers that will change when the meeting is closed.
        /// </summary>
        public IEnumerable<DocumentNumberChangeViewModel> DocumentNumberChanges { get; set; }

        /// <summary>
        /// Gets or sets a list of actions that have not been marked as discussed
        /// </summary>
        public IEnumerable<RecordActionPartialItemViewModel> ActionsNotDiscussed { get; set; }
    }
}
