using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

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
        public VotingPeriod(DateTime start, DateTime end, DateTime votingAssociationDate, int meetingId)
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
        public VotingPeriod(DateTime start, DateTime end, int meetingId, int id)
            : base(id)
        {
            PeriodStart = start;
            PeriodEnd = end;
            MeetingId = meetingId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriod"/> class.
        /// </summary>
        protected VotingPeriod()
        {
        }

        /// <summary>
        /// Gets a string representation of the status of the voting period.
        /// </summary>
        public string Status
        {
            get
            {
                return GetStatusForVotingPeriod();
            }
        }

        /// <summary>
        /// Gets the start date of the Voting Period.
        /// </summary>
        [DisplayName("Period Start")]
        public DateTime PeriodStart { get; private set; }

        /// <summary>
        /// Gets the end date of the Voting Period.
        /// </summary>
        [DisplayName("Period End")]
        public DateTime PeriodEnd { get; private set; }

        /// <summary>
        /// Gets the cut-off date for a document being allowed into a Meeting's Voting Period.
        /// </summary>
        public virtual DateTime VotingAssociationDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the Voting Period is active.
        /// </summary>
        public bool Active
        {
            get
            {
                return VotingPeriodIsActive();
            }
        }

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
        /// Change the <see cref="PeriodStart"/> value.
        /// </summary>
        /// <param name="newDate">The new value to change the <see cref="PeriodStart"/> property to.</param>
        public void ChangePeriodStart(DateTime newDate)
        {
            PeriodStart = newDate;
        }

        /// <summary>
        /// Change the <see cref="PeriodEnd"/> value.
        /// </summary>
        /// <param name="newDate">The new value to change the <see cref="PeriodEnd"/> property to.</param>
        public void ChangePeriodEnd(DateTime newDate)
        {
            PeriodEnd = newDate;
        }

        /// <summary>
        /// Change the VotingAssociationEnd date.
        /// Changes the time to be at the end of the day.
        /// </summary>
        /// <param name="newVotingAssociationDate">The new date.</param>
        public void ChangeVotingAssociationEnd(DateTime newVotingAssociationDate)
        {
            VotingAssociationDate = newVotingAssociationDate;
        }

        /// <summary>
        /// Return a boolean value as to whether the voting period is active.
        /// </summary>
        /// <returns>Boolean value indicating whether the voting period is active.</returns>
        private bool VotingPeriodIsActive()
        {
            return DateTime.UtcNow < PeriodEnd && DateTime.UtcNow > PeriodStart;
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
