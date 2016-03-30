using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class VotingHistory : DataStoreEntityBase
    {
        [ForeignKey("DocumentVoting")]
        public int DocumentVotingId { get; private set; }

        public int NationId { get; private set; }

        [ForeignKey("Section")]
        public int SectionId { get; private set; }

        public DateTime VoteDate { get; private set; }

        public virtual DocumentVotingLink DocumentVoting { get; set; }

        public virtual Section Section { get; set; }

        #region constructors

        protected VotingHistory()
        {
        }

        public VotingHistory(int docVoteId, int nationId, int sectionId, int id = default(int))
            : base(id)
        {
            DocumentVotingId = docVoteId;
            NationId = nationId;
            SectionId = sectionId;
            VoteDate = DateTime.UtcNow;
        }

        #endregion
    }
}
