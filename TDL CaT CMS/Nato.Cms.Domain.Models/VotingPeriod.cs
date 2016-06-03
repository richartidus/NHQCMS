using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Domain.Models
{
    public class VotingPeriod : DataStoreEntityBase
    {
        protected VotingPeriod()
        {
        }

        public VotingPeriod(DateTime start, DateTime end, DateTime votingAssociationDate, int meetingId)
        {
            PeriodStart = start;
            PeriodEnd = end;
            VotingAssociationDate = votingAssociationDate;
            MeetingId = meetingId;
        }

        public VotingPeriod(DateTime start, DateTime end, int meetingId, int id)
            : base(id)
        {
            PeriodStart = start;
            PeriodEnd = end;
            MeetingId = meetingId;
        }

        [DisplayName("Period Start")]
        public DateTime PeriodStart { get; private set; }

        [DisplayName("Period End")]
        public DateTime PeriodEnd { get; private set; }

        /// <summary>
        /// The cut-off date for a document being allowed into a Meeting's Voting Period.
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

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        public virtual Meeting Meeting { get; set; }

        public void ChangePeriodStart(DateTime newDate)
        {
            PeriodStart = newDate;
        }

        public void ChangePeriodEnd(DateTime newDate)
        {
            PeriodEnd = newDate;
        }

        /// <summary>
        /// Change the VotingAssociationEnd date.
        /// Changes the time to be at the end of the day.
        /// </summary>
        /// <param name="NewVotingAssociationEnd">The new date.</param>
        public void ChangeVotingAssociationEnd(DateTime NewVotingAssociationEnd)
        {
            VotingAssociationDate = NewVotingAssociationEnd;
        }

        /// <summary>
        /// Return a boolean value as to whether the voting period is active.
        /// </summary>
        /// <returns>Boolean value indicating whether the voting period is active.</returns>
        private bool VotingPeriodIsActive()
        {
            return DateTime.UtcNow < PeriodEnd && DateTime.UtcNow > PeriodStart;
        }
    }
}
