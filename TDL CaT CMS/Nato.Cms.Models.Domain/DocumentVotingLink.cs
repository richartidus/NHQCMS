using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class DocumentVotingLink : DataStoreEntityBase<DocumentVotingLink, int>
    {
        [ForeignKey("Document")]
        public int DocumentId { get; private set; }


        public int VotingPeriodId { get; private set; }

        [DisplayName("Voting Began")]
        public DateTime VotingStarted { get; private set; }

        [DisplayName("Voting Finished")]
        public DateTime VotingEnded { get; private set; }

        protected DocumentVotingLink() { }

        public DocumentVotingLink(int docId, int votePeriodId)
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

        public virtual DocumentFile Document { get; set; }
    }
}
