using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Models
{
    public class VotingHistory : DataStoreEntityBase
    {
        public int NationId { get; private set; }

        [ForeignKey("Section")]
        public int SectionId { get; private set; }

        public DateTime VoteDate { get; private set; }

        public virtual RevisionVotingPeriodLink RevisionVotingPeriodLink { get; set; }

        public virtual Section Section { get; set; }

        #region constructors

        protected VotingHistory()
        {
        }

        public VotingHistory(RevisionVotingPeriodLink revisionVotingPeriodLink, int nationId, int sectionId, int id = default(int))
            : base(id)
        {
            RevisionVotingPeriodLink = revisionVotingPeriodLink;
            NationId = nationId;
            SectionId = sectionId;
            VoteDate = DateTime.UtcNow;
        }

        #endregion
    }
}
