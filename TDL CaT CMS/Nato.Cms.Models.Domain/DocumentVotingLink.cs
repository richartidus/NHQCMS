using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class DocumentVotingLink:DataStoreEntityBase<DocumentVotingLink,int>
    {
        [ForeignKey("Document")]
        public int DocumentId { get; private set; }

        [ForeignKey("VotePeriod")]
        public int VotingPeriodId { get; private set; }

        public DateTime VotingStarted { get; private set; }

        public DateTime VotingEnded { get; private set; }

        protected DocumentVotingLink() { }

        public DocumentVotingLink(int docId,int votePeriodId)
        {
            DocumentId = docId;
            VotingPeriodId = votePeriodId;
            VotingStarted = DateTime.UtcNow;
        }

        public void EndVoting()
        {
            VotingEnded = DateTime.UtcNow;
        }

        public void ChangeVotingStart(DateTime newDate)
        {
            VotingStarted = newDate;
        }

        public virtual VotingPeriod VotePeriod { get; set; }

        public virtual DocumentFile Document { get; set; }
    }
}
