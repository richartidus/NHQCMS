using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class VotingPeriod : DataStoreEntityBase
    {
        [DisplayName("Period Start")]
        public DateTime PeriodStart { get; private set; }
        [DisplayName("Period End")]
        public DateTime PeriodEnd { get; private set; }

        /// <summary>
        /// The cut-off date for a document being allowed into a Meeting's Voting Period.
        /// </summary>
        public virtual DateTime VotingAssociationDate { get; private set; }

        public bool Active { get; private set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        protected VotingPeriod() { }

        public VotingPeriod(DateTime start, DateTime end, DateTime votingAssociationDate, int meetingId) 
        {
            PeriodStart = start;
            PeriodEnd = end;
            VotingAssociationDate = votingAssociationDate.AddDays(1).AddSeconds(-1);
            MeetingId = meetingId;
        }

        public VotingPeriod(DateTime start, DateTime end, int meetingId, int id): base(id)
        {
            PeriodStart = start;
            PeriodEnd = end;
            MeetingId = meetingId;
            Active = false;
        }

        public void CloseVotingPeriod()
        {
            PeriodEnd = DateTime.UtcNow;
            Active = false;
        }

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
            VotingAssociationDate = NewVotingAssociationEnd.AddDays(1).AddSeconds(-1);
        }

        public void ActivatePeriod()
        {
            Active = true;
        }

        public virtual Meeting Meeting { get; set; }


    }
}
