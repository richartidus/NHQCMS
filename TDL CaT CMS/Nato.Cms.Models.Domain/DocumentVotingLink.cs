using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class DocumentVotingLink : DataStoreEntityBase
    {
        protected DocumentVotingLink()
        {
        }

        public DocumentVotingLink(int revId, int votePeriodId, DateTime periodEnd)
        {
            RevisionId = revId;
            VotingPeriodId = votePeriodId;
            VotingStarted = DateTime.UtcNow;
            VotingEnded = periodEnd;
        }

        public DocumentVotingLink(int revId, int votePeriodId, DateTime periodStart, DateTime periodEnd)
        {
            RevisionId = revId;
            VotingPeriodId = votePeriodId;
            VotingStarted = periodStart;
            VotingEnded = periodEnd;
        }

        [ForeignKey("Revision")]
        public int RevisionId { get; private set; }

        public int VotingPeriodId { get; private set; }

        [DisplayName("Voting Began")]
        public DateTime VotingStarted { get; private set; }

        [DisplayName("Voting Finished")]
        public DateTime VotingEnded { get; private set; }

        public virtual Revision Revision { get; set; }

        public void EndVoting()
        {
            VotingEnded = DateTime.UtcNow;
        }

        public void ChangeVotingStart(DateTime newDate)
        {
            VotingStarted = newDate;
        }

        public void ChangeVotingEnd(DateTime newDate)
        {
            VotingEnded = newDate;
        }
    }
}
