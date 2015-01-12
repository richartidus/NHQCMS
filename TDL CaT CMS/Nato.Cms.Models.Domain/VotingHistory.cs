using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class VotingHistory : DataStoreEntityBase<VotingHistory, int>
    {
        [ForeignKey("DocumentVoting")]
        public int DocumentVotingId { get; private set; }

        public int NationId { get; private set; }

        [ForeignKey("Movement")]
        public int MovementId { get; private set; }

        public DateTime VoteDate { get; private set; }

        #region constructors
        protected VotingHistory() { }

        public VotingHistory(int docVoteId, int nationId, int movementId, int id = default (int)) : base(id)
        {
            DocumentVotingId = docVoteId;
            NationId = nationId;
            MovementId = movementId;
            VoteDate = DateTime.UtcNow;
        }
        #endregion

        public virtual DocumentVotingLink DocumentVoting { get; set; }

        public virtual Movement Movement { get; set; }
    }
}
