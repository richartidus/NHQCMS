using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a voting period for a meeting.
    /// </summary>
    public class VotingPeriod : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriod"/> class.
        /// </summary>
        /// <param name="start">The start date of the Voting Period.</param>
        /// <param name="end">The end date of the Voting Period.</param>
        /// <param name="votingAssociationDate">The Voting Association End date of the Voting Period.</param>
        /// <param name="meetingId">The unique identifier for the Meeting that the Voting Period is being raised for.</param>
        public VotingPeriod(DateTimeOffset start, DateTimeOffset end, DateTimeOffset votingAssociationDate, int meetingId)
        {
            PeriodStart = start;
            PeriodEnd = end;
            VotingAssociationDate = votingAssociationDate;
            MeetingId = meetingId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriod"/> class.
        /// </summary>
        /// <param name="start">The start date of the Voting Period.</param>
        /// <param name="end">The end date of the Voting Period.</param>
        /// <param name="meetingId">The unique identifier for the Meeting that the Voting Period is being raised for.</param>
        /// <param name="id">The unique identifier for the existing Voting Period.</param>
        public VotingPeriod(DateTimeOffset start, DateTimeOffset end, int meetingId, int id)
            : base(id)
        {
            PeriodStart = start;
            PeriodEnd = end;
            MeetingId = meetingId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriod"/> class.
        /// </summary>
        /// <remarks>Used by Entity Framework.</remarks>
        protected VotingPeriod()
        {
        }

        /// <summary>
        /// Gets a string representation of the status of the voting period.
        /// </summary>
        public string Status => GetStatusForVotingPeriod();

        /// <summary>
        /// Gets the start date of the Voting Period.
        /// </summary>
        [DisplayName("Period Start")]
        public DateTimeOffset PeriodStart { get; private set; }

        /// <summary>
        /// Gets the end date of the Voting Period.
        /// </summary>
        [DisplayName("Period End")]
        public DateTimeOffset PeriodEnd { get; private set; }

        /// <summary>
        /// Gets the cut-off date for a document being allowed into a Meeting's Voting Period.
        /// </summary>
        public virtual DateTimeOffset VotingAssociationDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the Voting Period is active.
        /// </summary>
        public bool Active => VotingPeriodIsActive();

        /// <summary>
        /// Gets the foreign key for the Meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        /// <summary>
        /// Gets or sets the Meeting that the Voting Period is being raised for.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the links between a <see cref="Revision"/> and the current <see cref="VotingPeriod"/>.
        /// </summary>
        public virtual ICollection<RevisionVotingPeriodLink> RevisionVotingPeriodLinks { get; set; }

        /// <summary>
        /// Change the <see cref="PeriodStart"/> value.
        /// </summary>
        /// <param name="newDate">The new value to change the <see cref="PeriodStart"/> property to.</param>
        public void ChangePeriodStart(DateTimeOffset newDate)
        {
            PeriodStart = newDate;
        }

        /// <summary>
        /// Change the <see cref="PeriodEnd"/> value.
        /// </summary>
        /// <param name="newDate">The new value to change the <see cref="PeriodEnd"/> property to.</param>
        public void ChangePeriodEnd(DateTimeOffset newDate)
        {
            PeriodEnd = newDate;
        }

        /// <summary>
        /// Change the VotingAssociationEnd date.
        /// Changes the time to be at the end of the day.
        /// </summary>
        /// <param name="newVotingAssociationDate">The new date.</param>
        public void ChangeVotingAssociationEnd(DateTimeOffset newVotingAssociationDate)
        {
            VotingAssociationDate = newVotingAssociationDate;
        }

        /// <summary>
        /// Retrieve the <see cref="Revision"/> entities within the current <see cref="VotingPeriod"/>.
        /// </summary>
        /// <returns>Revisions that are within the current <see cref="VotingPeriod"/>.</returns>
        public IEnumerable<Revision> GetRevisionsInPeriod()
        {
            var revisions = RevisionVotingPeriodLinks
                .Where(link => link.Revision.Status == RevisionStatus.Approved
                    && link.Revision.Document.PaperType == Enums.PaperType.ChangeProposal)
                .Select(link => link.Revision);

            return revisions;
        }

        /// <summary>
        /// Return a boolean value as to whether the voting period is active.
        /// </summary>
        /// <returns>Boolean value indicating whether the voting period is active.</returns>
        private bool VotingPeriodIsActive()
        {
            return DateTime.UtcNow > PeriodStart && DateTime.UtcNow < PeriodEnd;
        }

        /// <summary>
        /// Return a string representation of the status of the voting period.
        /// </summary>
        /// <returns>String representation of the status of the voting period.</returns>
        private string GetStatusForVotingPeriod()
        {
            var status = "Closed";
            if (DateTime.UtcNow < PeriodStart)
            {
                status = "Pending";
            }
            else if (DateTime.UtcNow < PeriodEnd)
            {
                status = "Active";
            }

            return status;
        }
    }
}
