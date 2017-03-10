using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Models
{
    public class VotingHistory : DataStoreEntityBase
    {
        public int VotingEntityId { get; private set; }

        [ForeignKey("Section")]
        public int SectionId { get; private set; }

        public DateTime VoteDate { get; private set; }

        public virtual RevisionVotingPeriodLink RevisionVotingPeriodLink { get; set; }

        public virtual Section Section { get; set; }

        #region constructors

        protected VotingHistory()
        {
        }

        public VotingHistory(RevisionVotingPeriodLink revisionVotingPeriodLink, int votingEntityId, int sectionId, int id = default(int))
            : base(id)
        {
            RevisionVotingPeriodLink = revisionVotingPeriodLink;
            VotingEntityId = votingEntityId;
            SectionId = sectionId;
            VoteDate = DateTime.UtcNow;
        }

        #endregion
    }
}
