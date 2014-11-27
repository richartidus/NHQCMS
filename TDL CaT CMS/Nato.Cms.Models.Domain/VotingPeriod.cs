using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class VotingPeriod :DataStoreEntityBase<VotingPeriod, int>
    {
        public DateTime PeriodStart { get; private set; }

        public DateTime PeriodEnd { get; private set; }

        public bool Active { get; private set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        protected VotingPeriod() { }

        public VotingPeriod(DateTime start, DateTime end, int meetingId)
        {
            PeriodStart = start;
            PeriodEnd = end;
            MeetingId = meetingId;
        }

        public void CloseVotingPeriod()
        {
            PeriodEnd = DateTime.UtcNow;
        }

        public void ChangePeriodStart(DateTime newDate)
        {
            PeriodStart = newDate;
        }

        public virtual Meeting Meeting { get; set; }
    }
}
